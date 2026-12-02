namespace Project.Scripts.Game.Player.Input
{
    public interface IInputProvider
    {
        float GetMoveInput();
        float GetTurnInput();
        bool GetFireInput();
    }
}