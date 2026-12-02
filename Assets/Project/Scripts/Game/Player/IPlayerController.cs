using Project.Scripts.Game.Units.Control;

namespace Project.Scripts.Game.Player
{
    public interface IPlayerController
    {
        UnitActionCommand GetCommand();
    }
}