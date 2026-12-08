using System;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Core.Services
{
    public class CameraController : ITickable
    {
        private const float SizeMargin = 1.05f;

        private readonly Camera _camera;
        private readonly ArenaSettings _arenaSettings;

        private Rect _bounds;
        private float _lastAspect;
        private bool _isConfigured;

        public CameraController(Camera camera,  ArenaSettings arenaSettings)
        {
            if (camera == null)
                throw new ArgumentException(nameof(camera));

            _camera = camera;
            _arenaSettings = arenaSettings;
        }

        public void Configure(Rect bounds)
        {
            _bounds = bounds;
            _isConfigured = true;

            var position = _camera.transform.position;
            position.x = bounds.center.x;
            position.y = bounds.center.y;
            _camera.transform.position = position;

            UpdateCameraSize();
        }

        public void Tick()
        {
            if (!_isConfigured ||
                Mathf.Approximately(_camera.aspect, _lastAspect))
                return;

            // UpdateCameraSize();      //TODO : uncomment
        }

        private void UpdateCameraSize()
        {
            _lastAspect = _camera.aspect;

            var wallThickness = _arenaSettings.WallThickness / 2;

            var verticalSize = _bounds.height * 0.5f + wallThickness;
            var horizontalSize = (_bounds.width * 0.5f + wallThickness) / _lastAspect;

            _camera.orthographicSize =
                Mathf.Max(verticalSize, horizontalSize) * SizeMargin;
        }
    }
}