namespace Project.Scripts.Game.Units.Control.Commands
{
    public class UnitFireCommand
    {
        public bool IsRequested { get; }

        public UnitFireCommand(bool isRequested)
        {
            IsRequested = isRequested;
        }
    }
}