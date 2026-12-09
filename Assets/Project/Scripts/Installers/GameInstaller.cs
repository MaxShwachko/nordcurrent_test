using Project.Scripts.Game.AI.Core.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States.Impls;
using Project.Scripts.Game.AI.MovementStrategies.Factories.Impls;
using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services.Impls;
using Project.Scripts.Game.Collisions.Views;
using Project.Scripts.Game.Core.Save;
using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.Player.Inputs.Impls;
using Project.Scripts.Game.Player.Services.Impls;
using Project.Scripts.Game.UI.Controllers.Impls;
using Project.Scripts.Game.UI.Views.Impls;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Services.Spawn;
using Project.Scripts.Game.Weapon.Views;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _canvas;
        [SerializeField] private ProjectileView _projectilePrefab;
        [SerializeField] private SpriteRenderer _arenaFloorPrefab;
        [SerializeField] private CollisionTargetView _arenaWallPrefab;
        [SerializeField] private MainMenuView _mainMenuViewPrefab;
        [SerializeField] private HUDView _hudView;
        [SerializeField] private GameOverView _gameOverView;

        public override void InstallBindings()
        {
            BindEnemyAI();
            BindPlayer();
            BindUnits();
            BindArena();
            BindWeapons();
            BindCoreGameplay();
            BindUI();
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
            Container.BindInstance(_arenaFloorPrefab).WithId("ArenaFloor");
            Container.BindInstance(_arenaWallPrefab).WithId("ArenaWall");
        }

        private void BindCoreGameplay()
        {
            Container.BindInterfacesAndSelfTo<GameService>().AsSingle();
            Container.BindInstance(_camera);
            Container.BindInterfacesAndSelfTo<CameraController>().AsSingle();
            Container.Bind<GameSaveService>().AsSingle();
        }

        private void BindWeapons()
        {
            Container.BindMemoryPool<ProjectileView, ProjectileView.Pool>()
                .WithInitialSize(10)
                .FromComponentInNewPrefab(_projectilePrefab)
                .UnderTransformGroup("Projectiles");
        }

        private void BindUI()
        {

            Container.BindInterfacesAndSelfTo<MainMenuView>()
                .FromComponentInNewPrefab(_mainMenuViewPrefab)
                .UnderTransform(_canvas)
                .AsSingle();

            Container.BindInterfacesAndSelfTo<HUDView>()
                .FromComponentInNewPrefab(_hudView)
                .UnderTransform(_canvas)
                .AsSingle();

            Container.BindInterfacesAndSelfTo<GameOverView>()
                .FromComponentInNewPrefab(_gameOverView)
                .UnderTransform(_canvas)
                .AsSingle();

            Container.BindInterfacesTo<MainMenuController>().AsSingle();
            Container.BindInterfacesTo<HUDController>().AsSingle();
            Container.BindInterfacesTo<GameOverController>().AsSingle();

            // Container.BindInterfacesTo<WindowsService>().AsSingle();
        }
    }
}