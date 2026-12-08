using Project.Scripts.Game.UI.Views;

namespace Project.Scripts.Game.UI.Controllers
{
    public abstract class AUIController<TUIView> : IUIController<TUIView> where TUIView : IUIView
    {
        protected readonly TUIView View;

        protected AUIController(TUIView view)
        {
            View = view;
        }

        public abstract void Initialize();
        public abstract void Dispose();

        public void Show() => View.Show();
        public void Hide() => View.Hide();
    }
}