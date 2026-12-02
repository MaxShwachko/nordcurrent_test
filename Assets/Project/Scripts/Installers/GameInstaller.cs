using Project.Scripts.Game.AI.Core.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;
using Zenject;

namespace Project.Scripts.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindFactory<IAIContext, WanderingState, WanderingState.Factory>();
            Container.BindFactory<IAIContext, CollisionTurnState, CollisionTurnState.Factory>();

            Container.Bind<IAIStateFactory>()
                .To<WanderingStateFactory>()
                .AsTransient();

            Container.Bind<IAIStateFactory>()
                .To<CollisionTurnStateFactory>()
                .AsTransient();

            Container.BindInterfacesAndSelfTo<AIStateFactoryRegistry>().AsSingle();
            Container.BindInterfacesTo<AIUpdateService>().AsSingle();
        }
    }
}