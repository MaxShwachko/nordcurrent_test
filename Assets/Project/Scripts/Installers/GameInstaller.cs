using Project.Scripts.Game.AI.Core.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;
using Project.Scripts.Game.AI.MovementStrategies.Factories;
using Project.Scripts.Game.AI.MovementStrategies.Factories.Impls;
using Project.Scripts.Game.Player.Inputs;
using Project.Scripts.Game.Player.Inputs.Impls;
using Project.Scripts.Game.Player.Services;
using Project.Scripts.Game.Player.Services.Impls;
using Project.Scripts.Game.Units.Factories;
using Zenject;

namespace Project.Scripts.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindEnemyAI();
            BindPlayer();

            Container.Bind<UnitFactory>().AsSingle();
            Container.BindInterfacesTo<SmoothTurnMovementStrategyFactory>().AsSingle();
            Container.Bind<AIUnitFactory>().AsSingle();
            Container.Bind<PlayerUnitFactory>().AsSingle();
        }

        private void BindEnemyAI()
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

        private void BindPlayer()
        {
            Container.BindInterfacesTo<UnityInputProvider>().AsSingle();
            Container.BindInterfacesTo<PlayerUpdateService>().AsSingle();
        }
    }
}