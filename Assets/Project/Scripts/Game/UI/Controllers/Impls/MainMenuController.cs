using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.UI.Views.Impls;
using UnityEngine;

namespace Project.Scripts.Game.UI.Controllers.Impls
{
    public sealed class MainMenuController : AUIController<MainMenuView>
    {
        private readonly GameService _gameService;

        public MainMenuController(GameService gameService, MainMenuView view)
            : base(view)
        {
            _gameService = gameService;
        }

        public override void Initialize()
        {
            _gameService.MainMenuOpened += OnMainMenuOpened;
            _gameService.GameStarted += OnGameStarted;

            View.NewGameButton.onClick.AddListener(OnNewGameClicked);
            View.ContinueButton.onClick.AddListener(OnContinueClicked);
            View.ExitButton.onClick.AddListener(OnExitClicked);

            UpdateContinueButton();

            if (_gameService.IsInMainMenu)
                View.Show();
            else
                View.Hide();
        }

        private void OnMainMenuOpened()
        {
            UpdateContinueButton();
            View.Show();
        }

        private void OnGameStarted() => View.Hide();

        private void OnNewGameClicked() => _gameService.StartNewGame();

        private void OnContinueClicked()
        {
            if (!_gameService.ContinueGame())
                UpdateContinueButton();
        }

        private void OnExitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void UpdateContinueButton()
        {
            View.SetContinueButtonVisible(_gameService.HasValidSave);
        }

        public override void Dispose()
        {
            _gameService.MainMenuOpened -= OnMainMenuOpened;
            _gameService.GameStarted -= OnGameStarted;

            View.NewGameButton.onClick.RemoveListener(OnNewGameClicked);
            View.ContinueButton.onClick.RemoveListener(OnContinueClicked);
            View.ExitButton.onClick.RemoveListener(OnExitClicked);
        }
    }
}