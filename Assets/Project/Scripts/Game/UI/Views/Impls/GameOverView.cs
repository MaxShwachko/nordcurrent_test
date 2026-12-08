using TMPro;
using UnityEngine;

namespace Project.Scripts.Game.UI.Views.Impls
{
    public sealed class GameOverView : AUIView
    {
        [SerializeField] private TMP_Text _finalScoreText;
        
        public void SetScore(int score)
        {
            _finalScoreText.text = $"Score: {score}";
        }
    }
}