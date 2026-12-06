using Project.Scripts.Game.AI.Core.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;
using Project.Scripts.Game.AI.MovementStrategies.Factories;
using Project.Scripts.Game.AI.MovementStrategies.Factories.Impls;
using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services.Impls;
using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.Player.Inputs;
using Project.Scripts.Game.Player.Inputs.Impls;
using Project.Scripts.Game.Player.Services;
using Project.Scripts.Game.Player.Services.Impls;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Services.Spawn;
using Zenject;

namespace Project.Scripts.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindEnemyAI();
            BindPlayer();
            BindUnits();
            BindArena();
            
            Container.BindInterfacesTo<GameService>().AsSingle();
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
            Container.BindInterfacesAndSelfTo<AIUpdateService>().AsSingle();

            Container.BindInterfacesTo<SmoothTurnMovementStrategyFactory>().AsSingle();
        }

        private void BindPlayer()
        {
            Container.BindInterfacesTo<UnityInputProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerUpdateService>().AsSingle();
        }

        private void BindUnits()
        {
            Container.BindInterfacesAndSelfTo<UnitFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<AIUnitFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerUnitFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerSpawnService>().AsSingle();
            Container.BindInterfacesAndSelfTo<EnemySpawnService>().AsSingle();
        }

        private void BindArena()
        {
            Container.BindInterfacesTo<SpawnPointProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<ArenaFactory>().AsSingle();
        }
    }
}