using System;
using Project.Scripts.Game.AI.Core.StateMachine.States;

namespace Project.Scripts.Game.AI.Core.StateMachine
{
    public interface IAIStateMachine : IDisposable
    {
        void ChangeState(IAIState newState);
    }
}