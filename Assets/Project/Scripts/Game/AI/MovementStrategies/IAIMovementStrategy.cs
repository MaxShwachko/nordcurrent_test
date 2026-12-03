using Project.Scripts.Game.AI.Models;
using UnityEngine;

namespace Project.Scripts.Game.AI.MovementStrategies
{
    public interface IAIMovementStrategy
    {
        void SetIntent(AIMovementIntent intent);
        AIMovementResult CalculateCommand(Vector2 currentDirection, float deltaTime);
    }
}