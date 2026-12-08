using System;
using Project.Scripts.Game.AI.Core;
using Project.Scripts.Game.Collisions.Enums;
using Project.Scripts.Game.Collisions.Views;
using UnityEngine;

namespace Project.Scripts.Game.Units.Models
{
    public sealed class AIUnit : IDisposable
    {
        public Unit Unit { get; }

        public event Action<AIUnit> Died;

        private readonly IAIController _controller;

        private bool _isDead;
        private bool _isDisposed;

        public AIUnit(Unit unit, IAIController controller)
        {
            Unit = unit;
            _controller = controller;

            Unit.View.CollisionEntered += OnCollisionEntered;
        }

        private void OnCollisionEntered(
            CollisionTargetView target,
            Vector2 collisionNormal)
        {
            if (_isDead || _isDisposed)
                return;

            switch (target.Type)
            {
                case ECollisionTargetType.Player:
                case ECollisionTargetType.AIUnit:
                case ECollisionTargetType.Wall:
                    _controller.HandleCollision(collisionNormal);
                    break;

                case ECollisionTargetType.Projectile:
                    _isDead = true;
                    Died?.Invoke(this);
                    break;
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            Unit.View.CollisionEntered -= OnCollisionEntered;

            _controller.Dispose();
            Unit.Dispose();
        }
    }
}