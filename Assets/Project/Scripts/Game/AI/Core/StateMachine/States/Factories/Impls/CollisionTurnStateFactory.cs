using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls
{
    public class CollisionTurnStateFactory : IAIStateFactory
    {
        public EAIStateId Id => EAIStateId.CollisionTurn;

        private readonly CollisionTurnState.Factory _factory;

        public CollisionTurnStateFactory(CollisionTurnState.Factory factory)
        {
            _factory = factory;
        }

        public IAIState Create(IAIContext context)
        {
            return _factory.Create(context);
        }
    }
}