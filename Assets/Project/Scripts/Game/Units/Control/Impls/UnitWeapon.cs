using DG.Tweening;
using Project.Scripts.Game.Units.Control.Commands;
using Project.Scripts.Game.Units.Views;
using Project.Scripts.Game.Weapon.Views;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Units.Control.Impls
{
    public class UnitWeapon : IUnitWeapon
    {
        private readonly UnitView _unitView;
        private readonly IUnitMovement _movement;
        private readonly ProjectileView.Pool _projectilePool;
        private readonly WeaponSettings _settings;

        private float _nextFireTime;

        public UnitWeapon(
            UnitView unitView,
            IUnitMovement movement,
            ProjectileView.Pool projectilePool,
            WeaponSettings settings)
        {
            _unitView = unitView;
            _movement = movement;
            _projectilePool = projectilePool;
            _settings = settings;
        }

        public void ApplyCommand(UnitFireCommand command)
        {
            if (!command.IsRequested || Time.time < _nextFireTime)
                return;

            _nextFireTime = Time.time + _settings.FireCooldown;

            var projectile = _projectilePool.Spawn(_projectilePool);

            projectile.Launch(
                _unitView.transform.position,
                _movement.ForwardDirection,
                _settings.ProjectileSpeed,
                _unitView.Collider);

            DOVirtual.DelayedCall(
                    _settings.ProjectileLifetime,
                    projectile.Dispose)
                .SetLink(projectile.gameObject, LinkBehaviour.KillOnDisable);
        }
    }
}