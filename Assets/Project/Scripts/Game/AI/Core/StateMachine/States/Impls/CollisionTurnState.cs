using Project.Scripts.Game.AI.Enums;
using Project.Scripts.Game.AI.Models;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Impls
{
    public class CollisionTurnState : IAIState
    {
        public class Factory : PlaceholderFactory<IAIContext, CollisionTurnState> { }

        private readonly IAIContext _context;

        public CollisionTurnState(IAIContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            var angle = Random.Range(0f, 360f);

            var direction =
                Quaternion.Euler(0f, 0f, angle) * Vector2.up;

            _context.SetMovementIntent(
                new AIMovementIntent(
                    EAIMovementMode.TurningInPlace,
                    direction));
        }

        public void Exit()
        {
        }
    }
}