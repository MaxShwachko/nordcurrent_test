using Zenject;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Impls
{
    public class CollisionTurnState : IAIState
    {
        public class Factory : PlaceholderFactory<IAIContext, CollisionTurnState>
        {
        }

        private readonly IAIContext _context;

        public CollisionTurnState(IAIContext context)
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