using Project.Scripts.Game.Units.Control.Commands;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Units.Control.Impls
{
    public class RigidbodyUnitMovement : IUnitMovement
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly UnitSettings _settings;

        public Vector2 ForwardDirection => _rigidbody.transform.up;

        public RigidbodyUnitMovement(Rigidbody2D rigidbody, UnitSettings settings)
        {
            _rigidbody = rigidbody;
            _settings = settings;
        }

        public void ApplyCommand(UnitMovementCommand command)
        {
            _rigidbody.velocity = ForwardDirection * (command.Move * _settings.MovementSpeed);

            _rigidbody.angularVelocity = command.Turn * _settings.RotationSpeed;
        }
    }
}