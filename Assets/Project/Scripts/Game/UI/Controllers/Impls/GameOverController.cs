using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.UI.Views.Impls;

namespace Project.Scripts.Game.UI.Controllers.Impls
{
    public sealed class GameOverController : AUIController<GameOverView>
    {
        private readonly GameService _gameService;

        public GameOverController(GameService gameService, GameOverView view)
        : base(view)
        {
            _gameService = gameService;
        }

        public override void Initialize()
        {
            _gameService.GameOver += OnGameOver;

            if (_gameService.IsGameOver)
            {
                View.SetScore(_gameService.Score);
                View.Show();
            }
            else
                View.Hide();
        }

        private void OnGameOver()
        {
            View.SetScore(_gameService.Score);
            View.Show();
        }

        public override void Dispose()
        {
            _gameService.GameOver -= OnGameOver;
        }
    }
}