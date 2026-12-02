using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.AI.Core.Impls
{
    public class AIUpdateService : IAIUpdateService, IFixedTickable
    {
        private readonly HashSet<IAIController> _controllers = new();

        public void Register(IAIController controller)
        {
            _controllers.Add(controller);
        }

        public void Unregister(IAIController controller)
        {
            _controllers.Remove(controller);
        }

        public void FixedTick()
        {
            foreach (var controller in _controllers)
            {
                controller.FixedTick(Time.fixedDeltaTime);
            }
        }
    }
}