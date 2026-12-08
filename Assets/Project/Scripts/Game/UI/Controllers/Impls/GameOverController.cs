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
            _gameService.GameStarted += OnGameStarted;
            _gameService.MainMenuOpened += OnGameStarted;
            _gameService.GameOver += OnGameOver;

            View.RestartButton.onClick.AddListener(OnRestartClicked);
            View.MainMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (_gameService.IsGameOver)
            {
                View.SetScore(_gameService.Score);
                View.Show();
            }
            else
                View.Hide();
        }

        private void OnGameStarted() => View.Hide();

        private void OnGameOver()
        {
            View.SetScore(_gameService.Score);
            View.Show();
        }

        private void OnRestartClicked() => _gameService.StartNewGame();

        private void OnMainMenuClicked() => _gameService.ReturnToMainMenu();

        public override void Dispose()
        {
            _gameService.GameOver -= OnGameOver;
            _gameService.MainMenuOpened -= OnGameStarted;
            _gameService.GameStarted -= OnGameStarted;

            View.RestartButton.onClick.RemoveListener(OnRestartClicked);
            View.MainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }
    }
}