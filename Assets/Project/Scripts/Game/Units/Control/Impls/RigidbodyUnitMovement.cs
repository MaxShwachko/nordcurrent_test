using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.Units.Control.Impls
{
    public class RigidbodyUnitMovement : IUnitMovement
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly UnitSettings _settings;

        public Vector2 ForwardDirection => _rigidbody.transform.up;

        public RigidbodyUnitMovement(
            Rigidbody2D rigidbody,
            UnitSettings settings)
        {
            _rigidbody = rigidbody;
            _settings = settings;
        }

        public void ApplyCommand(UnitActionCommand command)
        {
            var deltaTime = Time.fixedDeltaTime;

            var position = _rigidbody.position +
                           ForwardDirection * 
                           (command.Move * _settings.MovementSpeed * deltaTime);

            var rotation = _rigidbody.rotation +
                           command.Turn *
                           _settings.RotationSpeed *
                           deltaTime;

            _rigidbody.MovePosition(position);
            _rigidbody.MoveRotation(rotation);
        }
    }
}