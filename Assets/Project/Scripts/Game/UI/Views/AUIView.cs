using UnityEngine;

namespace Project.Scripts.Game.UI.Views
{
    public class AUIView : MonoBehaviour, IUIView
    {
        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}