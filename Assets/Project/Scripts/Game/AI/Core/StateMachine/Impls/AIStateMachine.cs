using System;
using Project.Scripts.Game.AI.Core.StateMachine.States;

namespace Project.Scripts.Game.AI.Core.StateMachine.Impls
{
    public class AIStateMachine : IAIStateMachine
    {
        private IAIState _currentState;

        public void ChangeState(IAIState newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (ReferenceEquals(_currentState, newState))
                return;

            _currentState?.Exit();

            _currentState = newState;
            _currentState.Enter();
        }

        public void Dispose()
        {
            _currentState?.Exit();
            _currentState = null;
        }
    }
}