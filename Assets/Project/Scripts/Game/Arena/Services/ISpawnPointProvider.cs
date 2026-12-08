using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Views;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services
{
    public interface ISpawnPointProvider
    {
        void Initialize(ArenaView arenaView);
        Vector2 GetRandomSpawnPosition(ESpawnZone zone);
        float GetPlayerSpawnRotation(Vector2 position);
    }
}