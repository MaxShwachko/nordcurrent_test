namespace Project.Scripts.Game.AI.Core
{
    public interface IAIController
    {
        void Initialize();
        void HandleCollision();
        void FixedTick(float deltaTime);
        void Dispose();
    }
}