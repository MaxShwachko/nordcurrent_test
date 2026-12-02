using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls
{
    public class WanderingStateFactory : IAIStateFactory
    {
        public EAIStateId Id => EAIStateId.Wandering;

        private readonly WanderingState.Factory _factory;

        public WanderingStateFactory(WanderingState.Factory factory)
        {
            _factory = factory;
        }

        public IAIState Create(IAIContext context)
        {
            return _factory.Create(context);
        }
    }
}