using System.Collections.Generic;
using Project.Scripts.Game.Player.Controllers;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Player.Services.Impls
{
    public class PlayerUpdateService : IPlayerUpdateService, ITickable, IFixedTickable
    {
        private readonly HashSet<IPlayerController> _controllers = new();

        public void Register(IPlayerController controller)
        {
            _controllers.Add(controller);
        }

        public void Unregister(IPlayerController controller)
        {
            _controllers.Remove(controller);
        }

        public void Tick()
        {
            foreach (var controller in _controllers)
                controller.CaptureInput();
        }

        public void FixedTick()
        {
            foreach (var controller in _controllers)
                controller.FixedTick();
        }
    }
}