using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Units.Services.Spawn;
using Zenject;

namespace Project.Scripts.Game.Core.Services
{
    public class GameService : IInitializable
    {
        private readonly ArenaFactory _arenaFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly PlayerSpawnService _playerSpawnService;
        private readonly EnemySpawnService _enemySpawnService;
        private readonly CameraController _cameraController;

        public GameService(
            ArenaFactory arenaFactory,
            ISpawnPointProvider spawnPointProvider,
            PlayerSpawnService playerSpawnService,
            EnemySpawnService enemySpawnService,
            CameraController cameraController)
        {
            _arenaFactory = arenaFactory;
            _spawnPointProvider = spawnPointProvider;
            _playerSpawnService = playerSpawnService;
            _enemySpawnService = enemySpawnService;
            _cameraController = cameraController;
        }

        public void Initialize()
        {
            var arenaView = _arenaFactory.Create();
            _cameraController.Configure(arenaView.Bounds);

            _spawnPointProvider.Initialize(arenaView);

            _playerSpawnService.SpawnPlayer();
            _enemySpawnService.SpawnEnemies();
        }
    }
}