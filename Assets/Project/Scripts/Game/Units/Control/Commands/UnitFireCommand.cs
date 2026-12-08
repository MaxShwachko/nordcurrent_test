namespace Project.Scripts.Game.Units.Control.Commands
{
    public readonly struct UnitFireCommand
    {
        public bool IsRequested { get; }

        public UnitFireCommand(bool isRequested)
        {
            IsRequested = isRequested;
        }
    }
}