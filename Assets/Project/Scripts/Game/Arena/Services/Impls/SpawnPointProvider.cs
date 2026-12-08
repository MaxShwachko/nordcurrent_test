using System;
using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Views;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services.Impls
{
    public class SpawnPointProvider : ISpawnPointProvider
{
    private readonly float _spawnInset;

    private Rect _bounds;
    private bool _isInitialized;

    public SpawnPointProvider(ArenaSettings settings)
    {
        _spawnInset = settings.SpawnInset;
    }

    public void Initialize(ArenaView arenaView)
    {
        if (arenaView == null)
        {
            throw new ArgumentNullException(nameof(arenaView));
        }

        _bounds = arenaView.Bounds;

        if (_bounds.width <= _spawnInset * 2f ||
            _bounds.height <= _spawnInset * 2f)
        {
            throw new InvalidOperationException(
                "Arena bounds are too small for the configured SpawnInset.");
        }

        _isInitialized = true;
    }

    public Vector2 GetRandomSpawnPosition(ESpawnZone zone)
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException(
                "SpawnPointProvider has not been initialized.");
        }

        return zone switch
        {
            ESpawnZone.Corners => GetRandomCornerPosition(),
            ESpawnZone.Boundary => GetRandomBoundaryPosition(),
            _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, null)
        };
    }

    public float GetPlayerSpawnRotation(Vector2 position)
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException(
                "SpawnPointProvider has not been initialized.");
        }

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
        var side = UnityEngine.Random.Range(0, 4);

        return side switch
        {
            0 => new Vector2(
                _bounds.xMin + _spawnInset,
                UnityEngine.Random.Range(
                    _bounds.yMin + _spawnInset,
                    _bounds.yMax - _spawnInset)),

            1 => new Vector2(
                _bounds.xMax - _spawnInset,
                UnityEngine.Random.Range(
                    _bounds.yMin + _spawnInset,
                    _bounds.yMax - _spawnInset)),

            2 => new Vector2(
                UnityEngine.Random.Range(
                    _bounds.xMin + _spawnInset,
                    _bounds.xMax - _spawnInset),
                _bounds.yMin + _spawnInset),

            _ => new Vector2(
                UnityEngine.Random.Range(
                    _bounds.xMin + _spawnInset,
                    _bounds.xMax - _spawnInset),
                _bounds.yMax - _spawnInset)
        };
    }
}
}