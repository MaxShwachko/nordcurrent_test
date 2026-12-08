using System;
using Project.Scripts.Game.UI.Views;
using Zenject;

namespace Project.Scripts.Game.UI.Controllers
{
    public interface IUIController<TUIView> : IUIController where TUIView : IUIView
    { }

    public interface IUIController : IInitializable, IDisposable
    {
        void Show();
        void Hide();
    }
}