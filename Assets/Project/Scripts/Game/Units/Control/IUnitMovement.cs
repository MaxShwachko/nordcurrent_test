using UnityEngine;

namespace Project.Scripts.Game.Units.Control
{
    public interface IUnitMovement
    {
        Vector2 ForwardDirection { get; }

        void ApplyCommand(UnitActionCommand command);
    }
}