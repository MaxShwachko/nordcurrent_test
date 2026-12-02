using System;
using System.Collections.Generic;
using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Core.StateMachine.States.Factories;

namespace Project.Scripts.Game.AI.Core.StateMachine.States
{
    public class AIStateFactoryRegistry
    {
        private readonly Dictionary<EAIStateId, IAIStateFactory> _factories;

        public AIStateFactoryRegistry(List<IAIStateFactory> factories)
        {
            _factories = new Dictionary<EAIStateId, IAIStateFactory>();

            foreach (var factory in factories)
            {
                if (_factories.ContainsKey(factory.Id))
                {
                    throw new InvalidOperationException(
                        $"Duplicate AI state factory registration: {factory.Id}");
                }

                _factories.Add(factory.Id, factory);
            }
        }

        public IAIState Create(EAIStateId id, IAIContext context)
        {
            if (!_factories.TryGetValue(id, out var factory))
            {
                throw new ArgumentException(
                    $"Factory for AI state {id} not found.", nameof(id));
            }

            return factory.Create(context);
        }
    }
}