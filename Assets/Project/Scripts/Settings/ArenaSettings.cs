using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/ArenaSettings", fileName = "ArenaSettings")]
    public class ArenaSettings : ScriptableObject
    {
        [SerializeField, Min(0.1f)] private float _width = 40f;
        [SerializeField, Min(0.1f)] private float _height = 40f;
        [SerializeField, Min(0.1f)] private float _wallThickness = 1f;
        [SerializeField, Min(0.1f)] private float _spawnInset = 1f;

        public float Width => _width;
        public float Height => _height;
        public float WallThickness => _wallThickness;
        public float SpawnInset => _spawnInset;
    }
}