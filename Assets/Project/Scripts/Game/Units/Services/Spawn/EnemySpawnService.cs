
using System;
using System.Collections.Generic;
using DG.Tweening;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Core.Save.DTOs;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Units.Services.Spawn
{
    public sealed class EnemySpawnService : IDisposable
    {
        private readonly AIUnitFactory _unitFactory;
        private readonly ISpawnPointProvider _spawnPointProvider;
        private readonly SpawnSettings _spawnSettings;

        private readonly HashSet<AIUnit> _units = new();
        private readonly HashSet<Tween> _respawnTweens = new();

        private bool _isDisposed;

        public event Action EnemyKilled;

        public EnemySpawnService(
            AIUnitFactory unitFactory,
            ISpawnPointProvider spawnPointProvider,
            SpawnSettings spawnSettings)
        {
            _unitFactory = unitFactory;
            _spawnPointProvider = spawnPointProvider;
            _spawnSettings = spawnSettings;
        }

        public void SpawnEnemies()
        {
            for (var i = 0; i < _spawnSettings.InitialEnemyCount; i++)
                SpawnEnemy();
        }

        public List<UnitSaveData> GetSaveData()
        {
            var result = new List<UnitSaveData>(_units.Count);

            foreach (var enemy in _units)
            {
                var position = enemy.Unit.View.transform.position;

                result.Add(new UnitSaveData
                {
                    PositionX = position.x,
                    PositionY = position.y,
                    Rotation = enemy.Unit.View.transform.eulerAngles.z
                });
            }

            return result;
        }

        public void RestoreEnemies(List<UnitSaveData> data)
        {
            if (_isDisposed) return;

            ClearSession();

            var count = Mathf.Min(data.Count, _spawnSettings.InitialEnemyCount);

            for (var i = 0; i < count; i++)
            {
                var enemyData = data[i];

                SpawnEnemy(
                    new Vector2(enemyData.PositionX, enemyData.PositionY),
                    enemyData.Rotation);
            }

            for (var i = count; i < _spawnSettings.InitialEnemyCount; i++)
                ScheduleRespawn();
        }


        private void SpawnEnemy()
        {
            if (_isDisposed) return;

            if (!_spawnPointProvider.TryGetRandomSpawnPosition(
                    ESpawnZone.Boundary,
                    out var position,
                    out var rotation))
            {
                CreateRespawnTimer();
                return;
            }

            SpawnEnemy(position, rotation);
        }

        private void SpawnEnemy(Vector2 position, float rotation)
        {
            if (_isDisposed) return;

            var enemy = _unitFactory.Create(position, rotation);

            enemy.Died += OnEnemyDied;
            _units.Add(enemy);
        }

        private void ScheduleRespawn()
        {
            if (_isDisposed) 
                return;

            CreateRespawnTimer();
        }

        private void OnEnemyDied(AIUnit enemy)
        {
            enemy.Died -= OnEnemyDied;

            _units.Remove(enemy);
            enemy.Dispose();

            EnemyKilled?.Invoke();

            CreateRespawnTimer();
        }

        private void CreateRespawnTimer()
        {
            if (_isDisposed)
                return;

            Tween tween = null;

            tween = DOVirtual.DelayedCall(
                _spawnSettings.EnemyRespawnDelay,
                () =>
                {
                    _respawnTweens.Remove(tween);
                    SpawnEnemy();
                },
                false);

            _respawnTweens.Add(tween);
        }

        public void ClearSession()
        {
            if (_isDisposed) return;

            foreach (var tween in _respawnTweens)
                tween.Kill();

            _respawnTweens.Clear();

            foreach (var enemy in _units)
            {
                enemy.Died -= OnEnemyDied;
                enemy.Dispose();
            }

            _units.Clear();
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
