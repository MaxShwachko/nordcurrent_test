using Project.Scripts.Game.Arena.Enums;
using Project.Scripts.Game.Arena.Views;
using UnityEngine;

namespace Project.Scripts.Game.Arena.Services
{
    public interface ISpawnPointProvider
    {
        void Initialize(ArenaView arenaView);
        bool TryGetRandomSpawnPosition(ESpawnZone zone, out Vector2 position, out float rotation);
    }
}