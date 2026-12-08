using Project.Scripts.Game.Units.Control.Commands;

namespace Project.Scripts.Game.Units.Control
{
    public interface IUnitWeapon
    {
        void ApplyCommand(UnitFireCommand command);
    }
}