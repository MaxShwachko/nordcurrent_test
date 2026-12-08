using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.Game.UI.Views.Impls
{
    public sealed class HUDView : AUIView
    {
        [SerializeField] private Transform _livesContainer;
        [SerializeField] private Image _heartPrefab;
        [SerializeField] private TMP_Text _scoreText;

        private readonly List<Image> _hearts = new();

        public void SetLives(int lives)
        {
            lives = Mathf.Max(0, lives);

            while (_hearts.Count < lives)
            {
                var heart = Instantiate(_heartPrefab, _livesContainer);
                _hearts.Add(heart);
            }

            while (_hearts.Count > lives)
            {
                var lastIndex = _hearts.Count - 1;

                Destroy(_hearts[lastIndex].gameObject);
                _hearts.RemoveAt(lastIndex);
            }
        }

        public void SetScore(int score)
        {
            _scoreText.text = $"Score: {score}";
        }
    }
}