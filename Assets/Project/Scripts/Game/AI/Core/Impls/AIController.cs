using Project.Scripts.Game.AI.Core.StateMachine;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Models;
using Project.Scripts.Game.AI.MovementStrategies;
using Project.Scripts.Game.Units.Control;
using UnityEngine;

namespace Project.Scripts.Game.AI.Core.Impls
{
public class AIController : IAIController, IAIContext
{
    private readonly IAIStateMachine _stateMachine;
    private readonly AIStateFactoryRegistry _stateFactoryRegistry;
    private readonly IAIMovementStrategy _movementStrategy;
    private readonly IUnitMovement _unitMovement;
    private readonly AIUpdateService _updateService;

    private EAIStateId _currentStateId;
    private bool _hasCurrentState;
    private bool _isInitialized;
    private bool _isDisposed;
    private Vector2 _collisionNormal;

    public Vector2 ForwardDirection => _unitMovement.ForwardDirection;
    public Vector2 CollisionNormal => _collisionNormal;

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

    public void FixedTick(float deltaTime)
    {
        if (_isDisposed)
            return;

        var result = _movementStrategy.CalculateCommand(
            _unitMovement.ForwardDirection,
            deltaTime);

        _unitMovement.ApplyCommand(result.Command);

        if (result.IsIntentCompleted)
            OnIntentCompleted();
    }

    public void SetMovementIntent(AIMovementIntent intent)
    {
        _movementStrategy.SetIntent(intent);
    }

    public void HandleCollision(Vector2 collisionNormal)
    {
        if (_isDisposed || !_isInitialized)
            return;

        if (_currentStateId == EAIStateId.CollisionTurn)
            return;

        _collisionNormal = collisionNormal.normalized;

        ChangeState(EAIStateId.CollisionTurn);
    }

    public void ChangeState(EAIStateId stateId)
    {
        if (_isDisposed)
            return;

        if (_hasCurrentState && _currentStateId == stateId)
            return;

        var previousState = _hasCurrentState
            ? _currentStateId.ToString()
            : "None";

        var state = _stateFactoryRegistry.Create(stateId, this);

        _stateMachine.ChangeState(state);

        _currentStateId = stateId;
        _hasCurrentState = true;

        Debug.Log(
            $"[{Time.fixedTime:F2}] AI STATE CHANGED: " +
            $"{previousState} -> {stateId}.");
    }

    private void OnIntentCompleted()
    {
        if (_currentStateId != EAIStateId.CollisionTurn)
            return;

        Debug.Log(
            $"[{Time.fixedTime:F2}] AI TURN COMPLETED.");

        ChangeState(EAIStateId.Wandering);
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