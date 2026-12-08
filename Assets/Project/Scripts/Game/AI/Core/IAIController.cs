using UnityEngine;

namespace Project.Scripts.Game.AI.Core
{
    public interface IAIController
    {
        void Initialize();
        void HandleCollision(Vector2 collisionNormal);
        void FixedTick(float deltaTime);
        void Dispose();
    }
}