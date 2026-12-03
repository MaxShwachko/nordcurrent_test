using Project.Scripts.Game.Player.Inputs;
using Project.Scripts.Game.Units.Control;

namespace Project.Scripts.Game.Player.Controllers.Impls
{
    public class PlayerController : IPlayerController
    {
        private readonly IInputProvider _inputProvider;
        private readonly IUnitMovement _unitMovement;

        private float _moveInput;
        private float _turnInput;
        private bool _fireRequested;

        public PlayerController(
            IInputProvider inputProvider,
            IUnitMovement unitMovement)
        {
            _inputProvider = inputProvider;
            _unitMovement = unitMovement;
        }

        public void CaptureInput()
        {
            _moveInput = _inputProvider.GetMoveInput();
            _turnInput = _inputProvider.GetTurnInput();

            _fireRequested |= _inputProvider.GetFireInput();
        }

        public void FixedTick()
        {
            var command = new UnitActionCommand(
                _moveInput,
                _turnInput,
                _fireRequested);

            _fireRequested = false;

            _unitMovement.ApplyCommand(command);
        }
    }
}