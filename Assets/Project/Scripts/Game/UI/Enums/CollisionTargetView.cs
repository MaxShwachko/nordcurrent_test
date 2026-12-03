using UnityEngine;

namespace Project.Scripts.Game.UI.Enums
{
    public class CollisionTargetView : MonoBehaviour
    {
        [SerializeField] private ECollisionTargetType _type;

        public ECollisionTargetType Type => _type;
    }
}