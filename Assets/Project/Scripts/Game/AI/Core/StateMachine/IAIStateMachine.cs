using Project.Scripts.Game.AI.Core.StateMachine.States;

namespace Project.Scripts.Game.AI.Core.StateMachine
{
    public interface IAIStateMachine
    {
        void ChangeState(IAIState newState);
    }
}