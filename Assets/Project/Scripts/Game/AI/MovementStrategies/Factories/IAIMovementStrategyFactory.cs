using Project.Scripts.Settings;

namespace Project.Scripts.Game.AI.MovementStrategies.Factories
{
    public interface IAIMovementStrategyFactory
    {
        IAIMovementStrategy Create(UnitSettings unitSettings, AISettings aiSettings);
    }
}