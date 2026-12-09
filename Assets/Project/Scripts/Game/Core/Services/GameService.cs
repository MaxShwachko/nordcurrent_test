using System;
using Project.Scripts.Game.Arena.Factories;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Arena.Views;
using Project.Scripts.Game.Core.Save.DTOs;
using Project.Scripts.Game.Units.Services.Spawn;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Core.Services
{
    public sealed class GameService : IInitializable, ITickable, IDisposable
    {
        private const float SaveInterval = 30f;

        private readonly ArenaFactory _arenaFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly PlayerSpawnService _playerSpawnService;
        private readonly EnemySpawnService _enemySpawnService;
        private readonly CameraController _cameraController;
        private readonly GameSettings _gameSettings;
        private readonly GameSaveService _gameSaveService;

        private ArenaView _arenaView;
        private float _saveTimer;

        public int Lives { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsInMainMenu { get; private set; }

        public bool HasValidSave => _gameSaveService.HasValidSave;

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
            GameSettings gameSettings,
            GameSaveService gameSaveService)
        {
            _arenaFactory = arenaFactory;
            _spawnPointProvider = spawnPointProvider;
            _playerSpawnService = playerSpawnService;
            _enemySpawnService = enemySpawnService;
            _cameraController = cameraController;
            _gameSettings = gameSettings;
            _gameSaveService = gameSaveService;

            Lives = _gameSettings.InitialLives;
            Score = 0;
            IsGameOver = false;
            IsInMainMenu = true;
        }

        public void Initialize()
        {
            _playerSpawnService.PlayerDied += OnPlayerDied;
            _enemySpawnService.EnemyKilled += OnEnemyKilled;

            Application.quitting += OnApplicationQuitting;
            Application.focusChanged += OnApplicationFocus;

            MainMenuOpened?.Invoke();
        }

        public void StartNewGame()
        {
            _gameSaveService.DeleteSave();
            EndSession();

            Lives = _gameSettings.InitialLives;
            Score = 0;
            IsGameOver = false;
            IsInMainMenu = false;

            LivesChanged?.Invoke(Lives);
            ScoreChanged?.Invoke(Score);

            CreateArena();

            _playerSpawnService.SpawnPlayer();
            _enemySpawnService.SpawnEnemies();

            GameStarted?.Invoke();
        }

        public bool ContinueGame()
        {
            if (!_gameSaveService.TryLoad(out var data))
                return false;

            EndSession();

            Lives = data.Lives;
            Score = data.Score;
            IsGameOver = false;
            IsInMainMenu = false;

            LivesChanged?.Invoke(Lives);
            ScoreChanged?.Invoke(Score);

            CreateArena();

            _playerSpawnService.RestorePlayer(
                data.HasPlayer ? data.Player : null);

            _enemySpawnService.RestoreEnemies(data.Enemies);

            GameStarted?.Invoke();

            return true;
        }

        private void CreateArena()
        {
            _arenaView = _arenaFactory.Create();

            _cameraController.Configure(_arenaView.Bounds);
            _spawnPointProvider.Initialize(_arenaView);
        }

        public void ReturnToMainMenu()
        {
            _gameSaveService.DeleteSave();
            EndSession();

            IsGameOver = false;
            IsInMainMenu = true;

            MainMenuOpened?.Invoke();
        }

        private void EndSession()
        {
            _saveTimer = 0f;

            _playerSpawnService.ClearSession();
            _enemySpawnService.ClearSession();

            _arenaView?.Dispose();
            _arenaView = null;
        }

        public void Tick()
        {
            if (IsInMainMenu || IsGameOver)
                return;

            _saveTimer += Time.deltaTime;

            if (_saveTimer < SaveInterval)
                return;

            _saveTimer = 0f;
            SaveGame();
        }

        private void SaveGame()
        {
            if (IsInMainMenu || IsGameOver)
                return;

            var playerData = _playerSpawnService.GetSaveData();

            var data = new GameSaveData
            {
                SaveVersion = GameSaveData.CurrentSaveVersion,
                Lives = Lives,
                Score = Score,
                HasPlayer = playerData != null,
                Player = playerData ?? new UnitSaveData(),
                Enemies = _enemySpawnService.GetSaveData()
            };

            _gameSaveService.Save(data);
        }

        private void OnApplicationQuitting() => SaveGame();

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                SaveGame();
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
                _gameSaveService.DeleteSave();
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

            Application.quitting -= OnApplicationQuitting;
            Application.focusChanged -= OnApplicationFocus;

            EndSession();
        }
    }
}
