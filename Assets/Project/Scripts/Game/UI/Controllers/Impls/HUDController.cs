using Project.Scripts.Game.Core.Services;
using Project.Scripts.Game.UI.Views.Impls;

namespace Project.Scripts.Game.UI.Controllers.Impls
{
    public sealed class HUDController : AUIController<HUDView>
    {
        private readonly GameService _gameService;

        public HUDController(GameService gameService, HUDView view)
        : base(view)
        {
            _gameService = gameService;
        }

        public override void Initialize()
        {
            _gameService.LivesChanged += OnLivesChanged;
            _gameService.ScoreChanged += OnScoreChanged;
            _gameService.GameOver += OnGameOver;

            View.SetLives(_gameService.Lives);
            View.SetScore(_gameService.Score);
        }

        private void OnLivesChanged(int lives) => View.SetLives(lives);

        private void OnScoreChanged(int score) => View.SetScore(score);

        private void OnGameOver() => View.Hide();

        public override void Dispose()
        {
            _gameService.LivesChanged -= OnLivesChanged;
            _gameService.ScoreChanged -= OnScoreChanged;
            _gameService.GameOver -= OnGameOver;
        }
    }
}