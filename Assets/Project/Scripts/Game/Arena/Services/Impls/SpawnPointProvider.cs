using Project.Scripts.Game.Arena.Enums;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services.Impls
{
    public class SpawnPointProvider : ISpawnPointProvider
    {
        public Vector2 GetRandomSpawnPosition(ESpawnZone zone)
        {
            return Vector2.zero;        //TODO: temp dummy
        }
    }
}