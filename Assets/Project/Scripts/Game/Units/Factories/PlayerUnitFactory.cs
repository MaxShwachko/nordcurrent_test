using Project.Scripts.Game.Player.Controllers.Impls;
using Project.Scripts.Game.Player.Inputs;
using Project.Scripts.Game.Player.Services.Impls;
using Project.Scripts.Game.Units.Models;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Units.Factories
{
    public sealed class PlayerUnitFactory
    {
        private readonly UnitFactory _unitFactory;
        private readonly UnitPrefabSettings _prefabSettings;
        private readonly UnitSettings _playerSettings;
        private readonly IInputProvider _inputProvider;
        private readonly PlayerUpdateService _updateService;

        public PlayerUnitFactory(
            UnitFactory unitFactory,
            UnitPrefabSettings prefabSettings,
            [Inject(Id = "PlayerSettings")] UnitSettings playerSettings,
            IInputProvider inputProvider,
            PlayerUpdateService updateService)
        {
            _unitFactory = unitFactory;
            _prefabSettings = prefabSettings;
            _playerSettings = playerSettings;
            _inputProvider = inputProvider;
            _updateService = updateService;
        }

        public PlayerUnit Create(Vector2 position, float rotation)
        {
            var unit = _unitFactory.Create(
                _prefabSettings.PlayerPrefab,
                _playerSettings,
                position,
                rotation);

            var controller = new PlayerController(
                _inputProvider,
                unit.Movement);

            _updateService.Register(controller);

            return new PlayerUnit(
                unit,
                controller,
                _updateService);
        }
    }
}