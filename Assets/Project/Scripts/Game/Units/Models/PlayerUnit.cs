using System;
using Project.Scripts.Game.Player.Controllers;
using Project.Scripts.Game.Player.Services.Impls;

namespace Project.Scripts.Game.Units.Models
{
    public sealed class PlayerUnit : IDisposable
    {
        public Unit Unit { get; }

        private readonly IPlayerController _controller;
        private readonly PlayerUpdateService _updateService;

        private bool _isDisposed;

        public PlayerUnit(
            Unit unit,
            IPlayerController controller,
            PlayerUpdateService updateService)
        {
            Unit = unit;
            _controller = controller;
            _updateService = updateService;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            _updateService.Unregister(_controller);
            Unit.Dispose();
        }
    }
}