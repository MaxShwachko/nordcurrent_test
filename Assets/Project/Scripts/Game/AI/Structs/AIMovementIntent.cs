using Project.Scripts.Game.AI.Enums;
using UnityEngine;

namespace Project.Scripts.Game.AI.Structs
{
    public struct AIMovementIntent
    {
        public EAIMovementMode Mode { get; }
        public Vector2 TargetDirection { get; }

        public AIMovementIntent(
            EAIMovementMode mode,
            Vector2 targetDirection)
        {
            Mode = mode;
            TargetDirection = targetDirection.normalized;
        }
    }
}