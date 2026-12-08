using Project.Scripts.Game.Player.Inputs;
using Project.Scripts.Game.Units.Control.Commands;
using Project.Scripts.Game.Units.Models;
using UnityEngine;

namespace Project.Scripts.Game.Player.Controllers.Impls
{
    public class PlayerController : IPlayerController
    {
        private readonly IInputProvider _inputProvider;
        private readonly Unit _unit;

        private float _moveInput;
        private float _turnInput;
        private bool _fireRequested;

        public PlayerController(
            IInputProvider inputProvider,
            Unit unit)
        {
            _inputProvider = inputProvider;
            _unit = unit;
        }

        public void CaptureInput()
        {
            _moveInput = _inputProvider.GetMoveInput();
            _turnInput = _inputProvider.GetTurnInput();
            _fireRequested |= _inputProvider.GetFireInput();
        }

        public void FixedTick()
        {
            var turnInput = Mathf.Approximately(_moveInput, 0f)
                ? 0f
                : _turnInput;

            var movementCommand = new UnitMovementCommand(_moveInput, turnInput);
            var fireCommand = new UnitFireCommand(_fireRequested);

            _unit.Movement.ApplyCommand(movementCommand);
            _unit.Weapon.ApplyCommand(fireCommand);

            _fireRequested = false;
        }
    }
}