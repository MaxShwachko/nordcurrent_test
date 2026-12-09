using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.Game.UI.Views.Impls
{
    public sealed class MainMenuView : AUIView
    {
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _exitButton;

        public Button NewGameButton => _newGameButton;
        public Button ContinueButton => _continueButton;
        public Button ExitButton => _exitButton;

        public void SetContinueButtonVisible(bool isVisible)
        {
            _continueButton.gameObject.SetActive(isVisible);
        }
    }
}