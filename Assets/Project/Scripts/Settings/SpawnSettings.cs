using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/SpawnSettings", fileName = "SpawnSettings")]
    public class SpawnSettings : ScriptableObject
    {
        [Header("Player")]
        [SerializeField, Min(0f)] private float _playerRespawnDelay = 1f;

        [Header("Enemies")]
        [SerializeField, Min(0)] private int _initialEnemyCount = 1;
        [SerializeField, Min(0f)] private float _enemyRespawnDelay = 1f;

        public float PlayerRespawnDelay => _playerRespawnDelay;
        public int InitialEnemyCount => _initialEnemyCount;
        public float EnemyRespawnDelay => _enemyRespawnDelay;
    }
}