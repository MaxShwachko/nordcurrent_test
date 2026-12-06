using System;
using Project.Scripts.Game.Collisions.Views;
using UnityEngine;

namespace Project.Scripts.Game.Units.Views
{
    public class UnitView : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _collider;

        public Rigidbody2D Rigidbody => _rigidbody;
        public Collider2D Collider => _collider;

        public event Action<CollisionTargetView> CollisionEntered;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var target = collision.collider.GetComponentInParent<CollisionTargetView>();

            if (target != null)
                CollisionEntered?.Invoke(target);
        }
    }
}