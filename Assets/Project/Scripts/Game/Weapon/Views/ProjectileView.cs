
using Project.Scripts.Game.Collisions.Views;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.Weapon.Views
{
    public class ProjectileView : MonoBehaviour, IPoolable<IMemoryPool>, System.IDisposable
    {
        public class Pool : MonoPoolableMemoryPool<IMemoryPool, ProjectileView> { }

        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _collider;

        private IMemoryPool _pool;
        private Collider2D _ownerCollider;

        public Collider2D Collider => _collider;

        public void OnSpawned(IMemoryPool pool)
        {
            _pool = pool;
        }

        public void OnDespawned()
        {
            if (_ownerCollider != null)
                Physics2D.IgnoreCollision(_collider, _ownerCollider, false);

            _ownerCollider = null;

            _rigidbody.velocity = Vector2.zero;
            _rigidbody.angularVelocity = 0f;

            _pool = null;
        }

        public void Launch(
            Vector2 origin,
            Vector2 direction,
            float speed,
            Collider2D ownerCollider)
        {
            direction.Normalize();

            var rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0f, 0f, rotation);

            var spawnOffset =
                ownerCollider.bounds.extents.magnitude +
                _collider.bounds.extents.magnitude;

            _rigidbody.position = origin + direction * spawnOffset;
            _rigidbody.velocity = direction * speed;
            _rigidbody.angularVelocity = 0f;

            _ownerCollider = ownerCollider;
            Physics2D.IgnoreCollision(_collider, _ownerCollider, true);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var target = collision.collider.GetComponentInParent<CollisionTargetView>();

            if (target == null)
                return;

            Dispose();
        }

        public void Dispose()
        {
            if (_pool != null)
                _pool.Despawn(this);
        }
    }
}
