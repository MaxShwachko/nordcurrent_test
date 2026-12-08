using System;
using Project.Scripts.Game.Collisions.Enums;
using Project.Scripts.Game.Collisions.Views;
using Project.Scripts.Game.Player.Controllers;
using Project.Scripts.Game.Player.Services.Impls;
using UnityEngine;

namespace Project.Scripts.Game.Units.Models
{
    public sealed class PlayerUnit : IDisposable
    {
        public Unit Unit { get; }

        public event Action Died;

        private readonly IPlayerController _controller;
        private readonly PlayerUpdateService _updateService;

        private bool _isDisposed;
        private bool _isDead;

        public PlayerUnit(
            Unit unit,
            IPlayerController controller,
            PlayerUpdateService updateService)
        {
            Unit = unit;
            _controller = controller;
            _updateService = updateService;

            Unit.View.CollisionEntered += OnCollisionEntered;
        }

        private void OnCollisionEntered(CollisionTargetView target, Vector2 normal)
        {
            if (_isDead || target.Type != ECollisionTargetType.AIUnit)
                return;

            _isDead = true;
            Died?.Invoke();
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            Unit.View.CollisionEntered -= OnCollisionEntered;

            _updateService.Unregister(_controller);
            Unit.Dispose();
        }
    }
}