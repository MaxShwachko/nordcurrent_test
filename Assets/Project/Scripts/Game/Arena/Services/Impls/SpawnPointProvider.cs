
using System;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Services;
using Project.Scripts.Game.Arena.Views;
using Project.Scripts.Game.Units.Views;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services.Impls
{
    public sealed class SpawnPointProvider : ISpawnPointProvider
    {
        private const int MaxSpawnAttempts = 30;
        private const float SpawnSafetyMargin = 0.2f;

        private readonly float _spawnInset;
        private readonly SpawnColliderData _playerCollider;
        private readonly SpawnColliderData _enemyCollider;
        private readonly float _enemyCornerExclusion;

        private Rect _bounds;
        private bool _isInitialized;

        public SpawnPointProvider(
            ArenaSettings settings,
            UnitPrefabSettings prefabSettings)
        {
            _spawnInset = settings.SpawnInset;

            _playerCollider = new SpawnColliderData(
                prefabSettings.PlayerPrefab);

            _enemyCollider = new SpawnColliderData(
                prefabSettings.EnemyPrefab);

            _enemyCornerExclusion =
                _playerCollider.Radius +
                _enemyCollider.Radius +
                SpawnSafetyMargin;
        }

        public void Initialize(ArenaView arenaView)
        {
            if (arenaView == null)
                throw new ArgumentNullException(nameof(arenaView));

            _bounds = arenaView.Bounds;

            var boundaryInset = _spawnInset + _enemyCornerExclusion;

            if (_bounds.width <= boundaryInset * 2f ||
                _bounds.height <= boundaryInset * 2f)
            {
                throw new InvalidOperationException(
                    "Arena bounds are too small for the configured spawn zones.");
            }

            _isInitialized = true;
        }

        public bool TryGetRandomSpawnPosition(
            ESpawnZone zone,
            out Vector2 position,
            out float rotation)
        {
            if (!_isInitialized)
            {
                throw new InvalidOperationException(
                    "SpawnPointProvider has not been initialized.");
            }

            var collider = zone switch
            {
                ESpawnZone.Corners => _playerCollider,
                ESpawnZone.Boundary => _enemyCollider,
                _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, null)
            };

            Physics2D.SyncTransforms();

            for (var i = 0; i < MaxSpawnAttempts; i++)
            {
                Vector2 candidate;
                float candidateRotation;

                if (zone == ESpawnZone.Corners)
                {
                    candidate = GetRandomCornerPosition();
                    candidateRotation = GetPlayerSpawnRotation(candidate);
                }
                else
                {
                    candidate = GetRandomBoundaryPosition();
                    candidateRotation = UnityEngine.Random.Range(0f, 360f);
                }

                if (!IsPositionAvailable(
                        candidate,
                        candidateRotation,
                        collider))
                {
                    continue;
                }

                position = candidate;
                rotation = candidateRotation;
                return true;
            }

            position = default;
            rotation = default;
            return false;
        }

        private float GetPlayerSpawnRotation(Vector2 position)
        {
            return position.y > _bounds.center.y ? 180f : 0f;
        }

        private Vector2 GetRandomCornerPosition()
        {
            var x = UnityEngine.Random.Range(0, 2) == 0
                ? _bounds.xMin + _spawnInset
                : _bounds.xMax - _spawnInset;

            var y = UnityEngine.Random.Range(0, 2) == 0
                ? _bounds.yMin + _spawnInset
                : _bounds.yMax - _spawnInset;

            return new Vector2(x, y);
        }

        private Vector2 GetRandomBoundaryPosition()
        {
            var minX = _bounds.xMin + _spawnInset + _enemyCornerExclusion;
            var maxX = _bounds.xMax - _spawnInset - _enemyCornerExclusion;

            var minY = _bounds.yMin + _spawnInset + _enemyCornerExclusion;
            var maxY = _bounds.yMax - _spawnInset - _enemyCornerExclusion;

            return UnityEngine.Random.Range(0, 4) switch
            {
                0 => new Vector2(
                    _bounds.xMin + _spawnInset,
                    UnityEngine.Random.Range(minY, maxY)),

                1 => new Vector2(
                    _bounds.xMax - _spawnInset,
                    UnityEngine.Random.Range(minY, maxY)),

                2 => new Vector2(
                    UnityEngine.Random.Range(minX, maxX),
                    _bounds.yMin + _spawnInset),

                _ => new Vector2(
                    UnityEngine.Random.Range(minX, maxX),
                    _bounds.yMax - _spawnInset)
            };
        }

        private static bool IsPositionAvailable(
            Vector2 position,
            float rotation,
            SpawnColliderData collider)
        {
            var rotatedOffset =
                Quaternion.Euler(0f, 0f, rotation) *
                (Vector3)collider.Offset;

            var center = position + (Vector2)rotatedOffset;

            var overlaps = Physics2D.OverlapBoxAll(
                center,
                collider.Size,
                rotation);

            foreach (var overlap in overlaps)
            {
                if (overlap.GetComponentInParent<UnitView>() != null)
                    return false;
            }

            return true;
        }

        private readonly struct SpawnColliderData
        {
            public Vector2 Size { get; }
            public Vector2 Offset { get; }
            public float Radius { get; }

            public SpawnColliderData(UnitView unitView)
            {
                if (unitView == null)
                    throw new ArgumentNullException(nameof(unitView));

                if (unitView.Collider is not BoxCollider2D boxCollider)
                {
                    throw new InvalidOperationException(
                        $"{unitView.name} must have a BoxCollider2D.");
                }

                var scale = unitView.transform.localScale;

                var absoluteScale = new Vector2(
                    Mathf.Abs(scale.x),
                    Mathf.Abs(scale.y));

                Size = Vector2.Scale(boxCollider.size, absoluteScale);

                Offset = Vector2.Scale(
                    boxCollider.offset,
                    new Vector2(scale.x, scale.y));

                Radius = Offset.magnitude + Size.magnitude * 0.5f;
            }
        }
    }
}
