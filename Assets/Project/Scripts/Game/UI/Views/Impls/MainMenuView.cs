using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.Game.UI.Views.Impls
{
    public sealed class MainMenuView : AUIView
    {
        [SerializeField] private Button _newGameButton;

        public Button NewGameButton => _newGameButton;
    }
}