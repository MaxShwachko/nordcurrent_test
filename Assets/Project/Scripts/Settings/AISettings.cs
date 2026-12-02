using UnityEngine;

namespace Project.Scripts.Settings
{
    
    [CreateAssetMenu(menuName = "Settings/AISettings", fileName = "AISettings")]
    public class AISettings : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0.01f)] private float _turnRadius = 2f;
        [SerializeField, Min(0f)] private float _directionChangeInterval = 3f;
        [SerializeField, Min(0f)] private float _rotationSpeed = 180f;

        public float TurnRadius => _turnRadius;
        public float DirectionChangeInterval => _directionChangeInterval;
        public float RotationSpeed => _rotationSpeed;
    }
}