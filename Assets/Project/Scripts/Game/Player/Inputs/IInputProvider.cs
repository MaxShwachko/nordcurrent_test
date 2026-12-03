namespace Project.Scripts.Game.Player.Inputs
{
    public interface IInputProvider
    {
        float GetMoveInput();
        float GetTurnInput();
        bool GetFireInput();
    }
}