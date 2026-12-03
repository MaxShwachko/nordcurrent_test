using Project.Scripts.Game.AI.MovementStrategies.Impls;
using Project.Scripts.Settings;

namespace Project.Scripts.Game.AI.MovementStrategies.Factories.Impls
{
    public class SmoothTurnMovementStrategyFactory : IAIMovementStrategyFactory
    {
        public IAIMovementStrategy Create(
            UnitSettings unitSettings,
            AISettings aiSettings)
        {
            return new SmoothTurnMovementStrategy(unitSettings, aiSettings);
        }
    }
}