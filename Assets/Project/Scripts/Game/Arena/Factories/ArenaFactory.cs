using System;
using Project.Scripts.Game.Arena.Views;
using Project.Scripts.Game.Collisions.Views;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Arena.Factories
{
    public class ArenaFactory
{
    private readonly ArenaSettings _settings;
    private readonly SpriteRenderer _floorPrefab;
    private readonly CollisionTargetView _wallPrefab;

    public ArenaFactory(
        ArenaSettings settings,
        [Inject(Id = "ArenaFloor")] SpriteRenderer floorPrefab,
        [Inject(Id = "ArenaWall")] CollisionTargetView wallPrefab)
    {
        _settings = settings;
        _floorPrefab = floorPrefab;
        _wallPrefab = wallPrefab;
    }

    public ArenaView Create()
    {
        ValidateSettings();

        var root = new GameObject("Arena");

        try
        {
            var arenaView = root.AddComponent<ArenaView>();

            CreateFloor(root.transform);

            CreateWall(
                root.transform,
                "TopWall",
                new Vector2(0f, _settings.Height / 2f + _settings.WallThickness / 2f),
                new Vector2(_settings.Width + 2f * _settings.WallThickness, _settings.WallThickness));

            CreateWall(
                root.transform,
                "BottomWall",
                new Vector2(0f, -_settings.Height / 2f - _settings.WallThickness / 2f),
                new Vector2(_settings.Width + 2f * _settings.WallThickness, _settings.WallThickness));

            CreateWall(
                root.transform,
                "LeftWall",
                new Vector2(-_settings.Width / 2f - _settings.WallThickness / 2f, 0f),
                new Vector2(_settings.WallThickness, _settings.Height));

            CreateWall(
                root.transform,
                "RightWall",
                new Vector2(_settings.Width / 2f + _settings.WallThickness / 2f, 0f),
                new Vector2(_settings.WallThickness, _settings.Height));

            var bounds = new Rect(
                -_settings.Width / 2f,
                -_settings.Height / 2f,
                _settings.Width,
                _settings.Height);

            arenaView.Initialize(bounds);

            return arenaView;
        }
        catch
        {
            UnityEngine.Object.Destroy(root);
            throw;
        }
    }

    private void CreateFloor(Transform parent)
    {
        var floor = UnityEngine.Object.Instantiate(_floorPrefab, parent);

        floor.name = "ArenaFloor";
        floor.transform.localPosition = Vector3.zero;
        floor.transform.localRotation = Quaternion.identity;
        floor.transform.localScale = Vector3.one;

        if (floor.drawMode != SpriteDrawMode.Tiled)
        {
            throw new InvalidOperationException(
                "ArenaFloor SpriteRenderer must use Tiled Draw Mode.");
        }

        floor.size = new Vector2(_settings.Width, _settings.Height);
    }

    private void CreateWall(
        Transform parent,
        string wallName,
        Vector2 position,
        Vector2 size)
    {
        var collisionTarget = UnityEngine.Object.Instantiate(_wallPrefab, parent);

        collisionTarget.name = wallName;

        var wallTransform = collisionTarget.transform;
        var spriteRenderer = collisionTarget.GetComponent<SpriteRenderer>();
        var collider = collisionTarget.GetComponent<BoxCollider2D>();

        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            throw new InvalidOperationException(
                $"{wallName} prefab must have a SpriteRenderer with a Sprite.");
        }

        if (collider == null)
        {
            throw new InvalidOperationException(
                $"{wallName} prefab must have a BoxCollider2D.");
        }

        wallTransform.localPosition = position;
        wallTransform.localRotation = Quaternion.identity;
        wallTransform.localScale = Vector3.one;

        if (spriteRenderer.drawMode == SpriteDrawMode.Simple)
        {
            var spriteSize = spriteRenderer.sprite.bounds.size;

            wallTransform.localScale = new Vector3(
                size.x / spriteSize.x,
                size.y / spriteSize.y,
                1f);

            collider.size = spriteSize;
        }
        else
        {
            spriteRenderer.size = size;
            collider.size = size;
        }

        collider.offset = Vector2.zero;
        collider.isTrigger = false;
    }

    private void ValidateSettings()
    {
        if (_settings.Width <= 0f ||
            _settings.Height <= 0f ||
            _settings.WallThickness <= 0f)
        {
            throw new InvalidOperationException(
                "Arena dimensions and wall thickness must be greater than zero.");
        }
    }
}
}