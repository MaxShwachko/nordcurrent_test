using System;
using Project.Scripts.Game.Units.Control;
using Project.Scripts.Game.Units.Views;
using Object = UnityEngine.Object;

namespace Project.Scripts.Game.Units.Models
{
    public sealed class Unit : IDisposable
    {
        public UnitView View { get; }
        public IUnitMovement Movement { get; }

        private bool _isDisposed;

        public Unit(UnitView view, IUnitMovement movement)
        {
            View = view;
            Movement = movement;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            if (View != null)
                Object.Destroy(View.gameObject);
        }
    }
}