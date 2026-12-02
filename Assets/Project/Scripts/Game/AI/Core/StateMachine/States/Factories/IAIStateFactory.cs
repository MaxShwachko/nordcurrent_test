using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Factories
{
    public interface IAIStateFactory
    {
        EAIStateId Id { get; }

        IAIState Create(IAIContext context);
    }
}