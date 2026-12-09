using System;
using System.Collections.Generic;

namespace Project.Scripts.Game.Core.Save.DTOs
{
    [Serializable]
    public sealed class GameSaveData
    {
        public const int CurrentSaveVersion = 1;

        public int SaveVersion;
        public int Lives;
        public int Score;

        public bool HasPlayer;
        public UnitSaveData Player;

        public List<UnitSaveData> Enemies;
    }
}