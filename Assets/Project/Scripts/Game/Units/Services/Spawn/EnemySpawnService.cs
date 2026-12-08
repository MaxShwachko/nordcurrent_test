
using System;
using System.Collections.Generic;
using DG.Tweening;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Units.Factories;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;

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

        private void SpawnEnemy()
        {
            if (_isDisposed) return;

            var position = _spawnPointProvider.GetRandomSpawnPosition(
                ESpawnZone.Boundary);

            var rotation = UnityEngine.Random.Range(0f, 360f);

            var enemy = _unitFactory.Create(position, rotation);

            enemy.Died += OnEnemyDied;
            _units.Add(enemy);
        }

        private void OnEnemyDied(AIUnit enemy)
        {
            enemy.Died -= OnEnemyDied;

            _units.Remove(enemy);
            enemy.Dispose();

            EnemyKilled?.Invoke();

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
