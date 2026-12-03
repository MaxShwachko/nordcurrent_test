using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.AI.Core.Impls
{
    public class AIUpdateService : IFixedTickable
    {
        private readonly HashSet<IAIController> _controllers = new();

        public void Register(IAIController controller) =>
            _controllers.Add(controller);

        public void Unregister(IAIController controller) =>
            _controllers.Remove(controller);

        public void FixedTick()
        {
            foreach (var controller in _controllers.ToArray())
            {
                if (_controllers.Contains(controller))
                    controller.FixedTick(Time.fixedDeltaTime);
            }
        }
    }
}