using System;
using Project.Scripts.Game.AI.Core;

namespace Project.Scripts.Game.Units.Models
{
    public sealed class AIUnit : IDisposable
    {
        public Unit Unit { get; }

        private readonly IAIController _controller;
        private bool _isDisposed;

        public AIUnit(Unit unit, IAIController controller)
        {
            Unit = unit;
            _controller = controller;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            _controller.Dispose();
            Unit.Dispose();
        }
    }
}