namespace Project.Scripts.Game.Units.Control
{
    public class UnitActionCommand
    {
        public float Move { get; }
        public float Turn { get; }
        public bool Fire { get; }

        public UnitActionCommand(float move, float turn, bool fire = false)
        {
            Move = UnityEngine.Mathf.Clamp(move, -1f, 1f);
            Turn = UnityEngine.Mathf.Clamp(turn, -1f, 1f);
            Fire = fire;
        }
    }
}