namespace Project.Scripts.Game.Units.Control.Commands
{
    public  readonly struct UnitMovementCommand
    {
        public float Move { get; }
        public float Turn { get; }

        public UnitMovementCommand(float move, float turn)
        {
            Move = move;
            Turn = turn;
        }
    }
}