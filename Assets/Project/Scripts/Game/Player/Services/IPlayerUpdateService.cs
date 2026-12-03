using Project.Scripts.Game.Player.Controllers;

namespace Project.Scripts.Game.Player.Services
{
    public interface IPlayerUpdateService
    {
        void Register(IPlayerController controller);
        void Unregister(IPlayerController controller);
    }
}