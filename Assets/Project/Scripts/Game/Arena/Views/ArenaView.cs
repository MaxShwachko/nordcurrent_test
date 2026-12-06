using System;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Views
{
    public class ArenaView : MonoBehaviour, IDisposable
    {
        public Rect Bounds { get; private set; }

        public void Initialize(Rect bounds)
        {
            Bounds = bounds;
        }

        public void Dispose()
        {
            if (gameObject != null)
                Destroy(gameObject);
        }
    }
}