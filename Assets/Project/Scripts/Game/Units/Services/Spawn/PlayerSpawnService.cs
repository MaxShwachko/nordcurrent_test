
using System;
using DG.Tweening;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Core.Save;
using Project.Scripts.Game.Core.Save.DTOs;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Units.Services.Spawn
{
    public sealed class PlayerSpawnService : IDisposable
    {
        private readonly PlayerUnitFactory _playerUnitFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly SpawnSettings _spawnSettings;

        private PlayerUnit _playerUnit;
        private Tween _respawnTween;
        private bool _isDisposed;

        public event Action PlayerDied;

        public PlayerSpawnService(
            PlayerUnitFactory playerUnitFactory,
            ISpawnPointProvider spawnPointProvider,
            SpawnSettings spawnSettings)
        {
            _playerUnitFactory = playerUnitFactory;
            _spawnPointProvider = spawnPointProvider;
            _spawnSettings = spawnSettings;
        }

        public void SpawnPlayer()
        {
            if (_isDisposed) return;

            if (!_spawnPointProvider.TryGetRandomSpawnPosition(
                    ESpawnZone.Corners,
                    out var position,
                    out var rotation))
            {
                ScheduleRespawn();
                return;
            }

            SpawnPlayer(position, rotation);
        }

        public UnitSaveData GetSaveData()
        {
            if (_playerUnit == null)
                return null;

            var position = _playerUnit.Unit.View.transform.position;

            return new UnitSaveData
            {
                PositionX = position.x,
                PositionY = position.y,
                Rotation = _playerUnit.Unit.View.transform.eulerAngles.z
            };
        }

        public void RestorePlayer(UnitSaveData data)
        {
            if (_isDisposed)
                return;

            _respawnTween?.Kill();
            _respawnTween = null;

            if (data == null)
            {
                ScheduleRespawn();
                return;
            }

            var position = new Vector2(data.PositionX, data.PositionY);

            SpawnPlayer(position, data.Rotation);
        }

        private void SpawnPlayer(Vector2 position, float rotation)
        {
            _playerUnit = _playerUnitFactory.Create(position, rotation);
            _playerUnit.Died += OnPlayerDied;
        }

        public void ScheduleRespawn()
        {
            if (_isDisposed) return;

            _respawnTween?.Kill();

            _respawnTween = DOVirtual.DelayedCall(
                _spawnSettings.PlayerRespawnDelay,
                () =>
                {
                    _respawnTween = null;
                    SpawnPlayer();
                },
                false);
        }

        private void OnPlayerDied()
        {
            _playerUnit.Died -= OnPlayerDied;
            _playerUnit.Dispose();
            _playerUnit = null;

            PlayerDied?.Invoke();
        }

        public void ClearSession()
        {
            if (_isDisposed) return;

            _respawnTween?.Kill();
            _respawnTween = null;

            if (_playerUnit == null) return;

            _playerUnit.Died -= OnPlayerDied;
            _playerUnit.Dispose();
            _playerUnit = null;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            ClearSession();
            _isDisposed = true;
        }
    }
}
