using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.UI.Views.Impls;

namespace Project.Scripts.Game.UI.Controllers.Impls
{
    public sealed class MainMenuController : AUIController<MainMenuView>
    {
        private readonly GameService _gameService;

        public MainMenuController(GameService gameService, MainMenuView view)
            :base(view)
        {
            _gameService = gameService;
        }

        public override void Initialize()
        {
            _gameService.MainMenuOpened += OnMainMenuOpened;
            _gameService.GameStarted += OnGameStarted;

            View.NewGameButton.onClick.AddListener(OnPlayClicked);

            if (_gameService.IsInMainMenu)
                View.Show();
            else
                View.Hide();
        }

        private void OnMainMenuOpened() => View.Show();

        private void OnGameStarted() => View.Hide();

        private void OnPlayClicked() => _gameService.StartNewGame();

        public override void Dispose()
        {
            _gameService.MainMenuOpened -= OnMainMenuOpened;
            _gameService.GameStarted -= OnGameStarted;

            View.NewGameButton.onClick.RemoveListener(OnPlayClicked);
        }
    }
}