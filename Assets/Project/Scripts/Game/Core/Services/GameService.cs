using System;
using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Units.Services.Spawn;
using Project.Scripts.Settings;
using Zenject;

namespace Project.Scripts.Game.Core.Services
{
    public class GameService : IInitializable, IDisposable
    {
        private readonly ArenaFactory _arenaFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly PlayerSpawnService _playerSpawnService;
        private readonly EnemySpawnService _enemySpawnService;
        private readonly CameraController _cameraController;
        private readonly GameSettings _gameSettings;

        public int Lives { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }

        public event Action<int> LivesChanged;
        public event Action<int> ScoreChanged;
        public event Action GameOver;

        public GameService(
            ArenaFactory arenaFactory,
            ISpawnPointProvider spawnPointProvider,
            PlayerSpawnService playerSpawnService,
            EnemySpawnService enemySpawnService,
            CameraController cameraController,
            GameSettings gameSettings)
        {
            _arenaFactory = arenaFactory;
            _spawnPointProvider = spawnPointProvider;
            _playerSpawnService = playerSpawnService;
            _enemySpawnService = enemySpawnService;
            _cameraController = cameraController;
            _gameSettings = gameSettings;

            Lives = _gameSettings.InitialLives;
            Score = 0;
            IsGameOver = false;
        }

        public void Initialize()
        {
            _playerSpawnService.PlayerDied += OnPlayerDied;
            _enemySpawnService.EnemyKilled += OnEnemyKilled;

            var arenaView = _arenaFactory.Create();
            _cameraController.Configure(arenaView.Bounds);
            _spawnPointProvider.Initialize(arenaView);
            _playerSpawnService.SpawnPlayer();
            _enemySpawnService.SpawnEnemies();
        }

        private void OnPlayerDied()
        {
            if (IsGameOver) return;

            Lives--;
            LivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                IsGameOver = true;
                GameOver?.Invoke();
                return;
            }

            _playerSpawnService.ScheduleRespawn();
        }

        private void OnEnemyKilled()
        {
            if (IsGameOver) return;

            Score += _gameSettings.EnemyKillScore;
            ScoreChanged?.Invoke(Score);
        }

        public void Dispose()
        {
            _playerSpawnService.PlayerDied -= OnPlayerDied;
            _enemySpawnService.EnemyKilled -= OnEnemyKilled;
        }
    }
}