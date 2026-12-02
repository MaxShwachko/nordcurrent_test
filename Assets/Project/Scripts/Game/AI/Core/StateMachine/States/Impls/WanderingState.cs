using Zenject;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Impls
{
    public class WanderingState : IAIState
    {
        public class Factory : PlaceholderFactory<IAIContext, WanderingState>
        {
        }

        private readonly IAIContext _context;

        public WanderingState(IAIContext context)
        {
            _context = context;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }
    }
}