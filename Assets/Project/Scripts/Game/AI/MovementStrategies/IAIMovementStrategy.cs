using Project.Scripts.Game.AI.Structs;
using Project.Scripts.Game.Units.Control;
using UnityEngine;

namespace Project.Scripts.Game.AI.MovementStrategies
{
    public interface IAIMovementStrategy
    {
        void SetIntent(AIMovementIntent intent);
        UnitActionCommand CalculateCommand(Vector2 currentDirection, float deltaTime);
    }
}