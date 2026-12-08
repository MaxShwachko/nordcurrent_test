
using System;
using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Arena.Views;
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

        private ArenaView _arenaView;

        public int Lives { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsInMainMenu { get; private set; }

        public event Action<int> LivesChanged;
        public event Action<int> ScoreChanged;
        public event Action GameOver;
        public event Action GameStarted;
        public event Action MainMenuOpened;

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
            IsInMainMenu = true;
        }

        public void Initialize()
        {
            _playerSpawnService.PlayerDied += OnPlayerDied;
            _enemySpawnService.EnemyKilled += OnEnemyKilled;

            ReturnToMainMenu();
        }

        public void StartNewGame()
        {
            EndSession();

            Lives = _gameSettings.InitialLives;
            Score = 0;
            IsGameOver = false;
            IsInMainMenu = false;

            LivesChanged?.Invoke(Lives);
            ScoreChanged?.Invoke(Score);

            _arenaView = _arenaFactory.Create();

            _cameraController.Configure(_arenaView.Bounds);
            _spawnPointProvider.Initialize(_arenaView);

            _playerSpawnService.SpawnPlayer();
            _enemySpawnService.SpawnEnemies();

            GameStarted?.Invoke();
        }

        public void ReturnToMainMenu()
        {
            EndSession();

            IsGameOver = false;
            IsInMainMenu = true;

            MainMenuOpened?.Invoke();
        }

        private void EndSession()
        {
            _playerSpawnService.ClearSession();
            _enemySpawnService.ClearSession();

            _arenaView?.Dispose();
            _arenaView = null;
        }

        private void OnPlayerDied()
        {
            if (IsGameOver || IsInMainMenu) 
                return;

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
            if (IsGameOver || IsInMainMenu)
                return;

            Score += _gameSettings.EnemyKillScore;
            ScoreChanged?.Invoke(Score);
        }

        public void Dispose()
        {
            _playerSpawnService.PlayerDied -= OnPlayerDied;
            _enemySpawnService.EnemyKilled -= OnEnemyKilled;

            EndSession();
        }
    }
}
