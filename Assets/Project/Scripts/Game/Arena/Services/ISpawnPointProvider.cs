using Project.Scripts.Game.Arena.Enums;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services
{
    public interface ISpawnPointProvider
    {
        Vector2 GetRandomSpawnPosition(ESpawnZone zone);
    }
}