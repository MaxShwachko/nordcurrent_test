namespace Project.Scripts.Game.AI.Core
{
    public interface IAIUpdateService
    {
        void Register(IAIController controller);
        void Unregister(IAIController controller);
    }
}