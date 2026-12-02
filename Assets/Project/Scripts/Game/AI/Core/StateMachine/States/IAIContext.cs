using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Structs;

namespace Project.Scripts.Game.AI.Core.StateMachine.States
{
    public interface IAIContext
    {
        void SetMovementIntent(AIMovementIntent intent);
        void ChangeState(EAIStateId stateId);
    }
}