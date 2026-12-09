using System;

namespace Project.Scripts.Game.Core.Save.DTOs
{
    [Serializable]
    public sealed class UnitSaveData
    {
        public float PositionX;
        public float PositionY;
        public float Rotation;
    }
}