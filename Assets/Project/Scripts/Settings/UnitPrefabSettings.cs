using Project.Scripts.Game.Units.Views;
using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/UnitPrefabSettings", fileName = "UnitPrefabSettings")]
    public class UnitPrefabSettings : ScriptableObject
    {
        [SerializeField] private UnitView _playerPrefab;
        [SerializeField] private UnitView _enemyPrefab;

        public UnitView PlayerPrefab => _playerPrefab;
        public UnitView EnemyPrefab => _enemyPrefab;
    }
}