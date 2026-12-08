using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/GameSettings", fileName = "GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [SerializeField, Min(1)] private int _initialLives = 3;
        [SerializeField, Min(0)] private int _enemyKillScore = 100;

        public int InitialLives => _initialLives;
        public int EnemyKillScore => _enemyKillScore;
    }    
}
