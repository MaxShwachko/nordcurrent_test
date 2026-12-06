using Project.Scripts.Game.Units.Control.Impls;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Game.Units.Views;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Units.Factories
{
    public class UnitFactory
    {
        private readonly DiContainer _container;

        public UnitFactory(DiContainer container)
        {
            _container = container;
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

            return new Unit(view, movement);
        }
    }
}