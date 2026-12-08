using Project.Scripts.Game.AI.Enums;
using Project.Scripts.Game.AI.Models;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Impls
{
    public class CollisionTurnState : IAIState
    {
        private const float PerpendicularThreshold = 0.95f;

        public class Factory : PlaceholderFactory<IAIContext, CollisionTurnState> { }

        private readonly IAIContext _context;

        public CollisionTurnState(IAIContext context)
        {
            _context = context;
        }


        public void Enter()
        {
            var forward = _context.ForwardDirection;
            var normal = _context.CollisionNormal;

            Vector2 direction;

            if (Mathf.Abs(Vector2.Dot(forward, normal)) >= PerpendicularThreshold)
            {
                var angle = Random.Range(-90f, 90f);
                direction = Quaternion.Euler(0f, 0f, angle) * normal;
            }
            else
            {
                direction = normal;
            }

            Debug.Log(
                $"[{Time.fixedTime:F2}] AI COLLISION TURN: " +
                $"Forward={forward}, Normal={normal}, " +
                $"Dot={Vector2.Dot(forward, normal):F3}, Target={direction}");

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