using Project.Scripts.Game.Units.Control.Impls;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Game.Units.Views;
using Project.Scripts.Game.Weapon.Views;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Units.Factories
{
    public class UnitFactory
    {
        private readonly ProjectileView.Pool _projectilePool;
        private readonly WeaponSettings _weaponSettings;
        private readonly DiContainer _container;

        public UnitFactory(
            DiContainer container,
            ProjectileView.Pool projectilePool,
            WeaponSettings weaponSettings)
        {
            _container = container;
            _projectilePool = projectilePool;
            _weaponSettings = weaponSettings;
        }

        public Unit Create(
            UnitView prefab,
            UnitSettings settings,
            Vector2 position,
            float rotation)
        {
            var view = _container.InstantiatePrefabForComponent<UnitView>(
                prefab.gameObject);

            view.transform.position = position;
            view.transform.rotation = Quaternion.Euler(0f, 0f, rotation);

            var movement = new RigidbodyUnitMovement(
                view.Rigidbody,
                settings);

            var weapon = new UnitWeapon(
                view,
                movement,
                _projectilePool,
                _weaponSettings);

            return new Unit(view, movement, weapon);
        }
    }
}