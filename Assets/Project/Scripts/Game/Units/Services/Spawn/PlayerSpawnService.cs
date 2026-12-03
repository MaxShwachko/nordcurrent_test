using System;
using DG.Tweening;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;
using Zenject;

namespace Project.Scripts.Game.Units.Services.Spawn
{
    public sealed class PlayerSpawnService : IInitializable, IDisposable
    {
        private readonly PlayerUnitFactory _playerUnitFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly SpawnSettings _spawnSettings;

        private PlayerUnit _playerUnit;
        private Tween _respawnTween;
        private bool _isDisposed;

        public PlayerSpawnService(
            PlayerUnitFactory playerUnitFactory,
            ISpawnPointProvider spawnPointProvider,
            SpawnSettings spawnSettings)
        {
            _playerUnitFactory = playerUnitFactory;
            _spawnPointProvider = spawnPointProvider;
            _spawnSettings = spawnSettings;
        }

        public void Initialize()
        {
            SpawnPlayer();
        }

        private void SpawnPlayer()
        {
            if (_isDisposed) return;

            var position = _spawnPointProvider.GetRandomSpawnPosition(
                ESpawnZone.Corners);

            _playerUnit = _playerUnitFactory.Create(position, 0f);
            _playerUnit.Died += OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            _playerUnit.Died -= OnPlayerDied;
            _playerUnit.Dispose();
            _playerUnit = null;

            _respawnTween = DOVirtual.DelayedCall(
                _spawnSettings.PlayerRespawnDelay,
                SpawnPlayer, false);
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            _respawnTween?.Kill();

            if (_playerUnit != null)
            {
                _playerUnit.Died -= OnPlayerDied;
                _playerUnit.Dispose();
                _playerUnit = null;
            }
        }
    }
}