using System;
using Project.Scripts.Game.AI.Core.StateMachine.States;

namespace Project.Scripts.Game.AI.Core.StateMachine.Impls
{
    public sealed class AIStateMachine : IAIStateMachine
    {
        private IAIState _currentState;
        private bool _isDisposed;

        public void ChangeState(IAIState newState)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(AIStateMachine));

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
            if (_isDisposed)
                return;

            _isDisposed = true;

            _currentState?.Exit();
            _currentState = null;
        }
    }
}