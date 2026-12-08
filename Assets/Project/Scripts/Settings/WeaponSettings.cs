using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/WeaponSettings", fileName = "WeaponSettings")]
    public class WeaponSettings : ScriptableObject
    {
        [SerializeField, Min(0f)] private float _projectileSpeed = 15f;
        [SerializeField, Min(0f)] private float _projectileLifetime = 5f;
        [SerializeField, Min(0f)] private float _fireCooldown = 0.5f;

        public float ProjectileSpeed => _projectileSpeed;
        public float ProjectileLifetime => _projectileLifetime;
        public float FireCooldown => _fireCooldown;
    }
}