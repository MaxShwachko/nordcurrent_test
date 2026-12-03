using Project.Scripts.Game.Player.Controllers;

namespace Project.Scripts.Game.Player.Services.Impls
{
    using System.Collections.Generic;
    using System.Linq;
    using Zenject;

    public class PlayerUpdateService : ITickable, IFixedTickable
    {
        private readonly HashSet<IPlayerController> _controllers = new();

        public void Register(IPlayerController controller) =>
            _controllers.Add(controller);

        public void Unregister(IPlayerController controller) =>
            _controllers.Remove(controller);

        public void Tick()
        {
            foreach (var controller in _controllers.ToArray())
            {
                if (_controllers.Contains(controller))
                    controller.CaptureInput();
            }
        }

        public void FixedTick()
        {
            foreach (var controller in _controllers.ToArray())
            {
                if (_controllers.Contains(controller))
                    controller.FixedTick();
            }
        }
    }
}