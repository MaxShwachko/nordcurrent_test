using Project.Scripts.Game.AI.Core;
using Project.Scripts.Game.AI.Core.Impls;
using Project.Scripts.Game.AI.Core.StateMachine;
using Project.Scripts.Game.AI.Core.StateMachine.Impls;
using Project.Scripts.Game.AI.Core.StateMachine.States;
using Project.Scripts.Game.AI.MovementStrategies.Factories;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Units.Factories
{
    public sealed class AIUnitFactory
    {
        private readonly UnitFactory _unitFactory;
        private readonly UnitPrefabSettings _prefabSettings;
        private readonly UnitSettings _enemySettings;
        private readonly AISettings _aiSettings;
        private readonly IAIMovementStrategyFactory _movementStrategyFactory;
        private readonly AIStateFactoryRegistry _stateFactoryRegistry;
        private readonly AIUpdateService _updateService;

        public AIUnitFactory(
            UnitFactory unitFactory,
            UnitPrefabSettings prefabSettings,
            [Inject(Id = "EnemySettings")] UnitSettings enemySettings,
            AISettings aiSettings,
            IAIMovementStrategyFactory movementStrategyFactory,
            AIStateFactoryRegistry stateFactoryRegistry,
            AIUpdateService updateService)
        {
            _unitFactory = unitFactory;
            _prefabSettings = prefabSettings;
            _enemySettings = enemySettings;
            _aiSettings = aiSettings;
            _movementStrategyFactory = movementStrategyFactory;
            _stateFactoryRegistry = stateFactoryRegistry;
            _updateService = updateService;
        }

        public AIUnit Create(Vector2 position, float rotation)
        {
            var unit = _unitFactory.Create(
                _prefabSettings.EnemyPrefab,
                _enemySettings,
                position,
                rotation);

            IAIStateMachine stateMachine = null;
            IAIController controller = null;

            try
            {
                stateMachine = new AIStateMachine();

                var movementStrategy = _movementStrategyFactory.Create(
                    _enemySettings,
                    _aiSettings);

                controller = new AIController(
                    stateMachine,
                    _stateFactoryRegistry,
                    movementStrategy,
                    unit.Movement,
                    _updateService);

                controller.Initialize();

                return new AIUnit(unit, controller);
            }
            catch
            {
                if (controller != null)
                    controller.Dispose();
                else
                    stateMachine?.Dispose();

                unit.Dispose();

                throw;
            }
        }
    }
}