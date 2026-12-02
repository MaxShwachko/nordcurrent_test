using UnityEngine;

namespace Project.Scripts.Settings
{
    
    [CreateAssetMenu(menuName = "Settings/UnitSettings", fileName = "UnitSettings")]
    public class UnitSettings : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float _movementSpeed = 5f;
        [SerializeField, Min(0f)] private float _rotationSpeed = 180f;

        public float MovementSpeed => _movementSpeed;
        public float RotationSpeed => _rotationSpeed;
    }
}