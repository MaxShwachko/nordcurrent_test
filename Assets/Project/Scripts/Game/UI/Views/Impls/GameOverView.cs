using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.Game.UI.Views.Impls
{
    public sealed class GameOverView : AUIView
    {
        [SerializeField] private TMP_Text _finalScoreText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _mainMenuButton;

        public Button RestartButton => _restartButton;
        public Button MainMenuButton => _mainMenuButton;

        public void SetScore(int score)
        {
            _finalScoreText.text = $"Score: {score}";
        }
    }
}