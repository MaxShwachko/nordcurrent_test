using Project.Scripts.Game.Collisions.Enums;
using UnityEngine;

namespace Project.Scripts.Game.Collisions.Views
{
    public class CollisionTargetView : MonoBehaviour
    {
        [SerializeField] private ECollisionTargetType _type;

        public ECollisionTargetType Type => _type;
    }
}