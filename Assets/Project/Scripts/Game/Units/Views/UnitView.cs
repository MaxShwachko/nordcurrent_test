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

        public event Action<CollisionTargetView, Vector2> CollisionEntered;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var target = collision.collider.GetComponentInParent<CollisionTargetView>();

            if (target == null || collision.contactCount == 0)
                return;

            var contact = collision.GetContact(0);
            var normal = contact.normal;
            var directionToCenter = _rigidbody.position - contact.point;

            if (Vector2.Dot(normal, directionToCenter) < 0f)
                normal = -normal;

            CollisionEntered?.Invoke(target, normal);
        }
    }
}