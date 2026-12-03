using Project.Scripts.Game.AI.Core.StateMachine;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.MovementStrategies;
using Project.Scripts.Game.AI.Structs;
using Project.Scripts.Game.Units.Control;

namespace Project.Scripts.Game.AI.Core.Impls
{
    public class AIController : IAIController, IAIContext
{
    private readonly IAIStateMachine _stateMachine;
    private readonly AIStateFactoryRegistry _stateFactoryRegistry;
    private readonly IAIMovementStrategy _movementStrategy;
    private readonly IUnitMovement _unitMovement;
    private readonly AIUpdateService _updateService;

    private bool _isInitialized;
    private bool _isDisposed;

    public AIController(
        IAIStateMachine stateMachine,
        AIStateFactoryRegistry stateFactoryRegistry,
        IAIMovementStrategy movementStrategy,
        IUnitMovement unitMovement,
        AIUpdateService updateService)
    {
        _stateMachine = stateMachine;
        _stateFactoryRegistry = stateFactoryRegistry;
        _movementStrategy = movementStrategy;
        _unitMovement = unitMovement;
        _updateService = updateService;
    }

    public void Initialize()
    {
        if (_isInitialized || _isDisposed)
            return;

        _isInitialized = true;

        _updateService.Register(this);
        ChangeState(EAIStateId.Wandering);
    }

    public void HandleCollision()
    {
        if (_isDisposed)
            return;

        ChangeState(EAIStateId.CollisionTurn);
    }

    public void FixedTick(float deltaTime)
    {
        if (_isDisposed)
            return;

        var command = _movementStrategy.CalculateCommand(
            _unitMovement.ForwardDirection,
            deltaTime);

        _unitMovement.ApplyCommand(command);
    }

    public void SetMovementIntent(AIMovementIntent intent)
    {
        _movementStrategy.SetIntent(intent);
    }

    public void ChangeState(EAIStateId stateId)
    {
        var state = _stateFactoryRegistry.Create(stateId, this);
        _stateMachine.ChangeState(state);
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (_isInitialized)
            _updateService.Unregister(this);

        _stateMachine.Dispose();
    }
}
}