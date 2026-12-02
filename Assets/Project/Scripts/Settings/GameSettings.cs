using UnityEngine;

namespace Project.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/GameSettings", fileName = "GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [SerializeField] private int _testField;

        public int TestField => _testField;
    }    
}
