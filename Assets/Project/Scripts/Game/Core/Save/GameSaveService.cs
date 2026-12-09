
using System;
using System.IO;
using Project.Scripts.Game.Core.Save;
using Project.Scripts.Game.Core.Save.DTOs;
using UnityEngine;

namespace Project.Scripts.Game.Core.Services
{
    public sealed class GameSaveService
    {
        private const string SaveFileName = "GameSave.json";

        private readonly string _savePath =
            Path.Combine(Application.persistentDataPath, SaveFileName);

        public bool HasValidSave => TryLoad(out _);

        public void Save(GameSaveData data)
        {
            data.SaveVersion = GameSaveData.CurrentSaveVersion;

            var temporaryPath = _savePath + ".tmp";

            try
            {
                var json = JsonUtility.ToJson(data);
                File.WriteAllText(temporaryPath, json);

                if (File.Exists(_savePath))
                    File.Replace(temporaryPath, _savePath, null);
                else
                    File.Move(temporaryPath, _savePath);
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to save game: {exception}");

                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        public bool TryLoad(out GameSaveData data)
        {
            data = null;

            if (!File.Exists(_savePath))
                return false;

            try
            {
                var json = File.ReadAllText(_savePath);
                data = JsonUtility.FromJson<GameSaveData>(json);

                if (IsValid(data))
                    return true;

                data = null;
                DeleteSave();
                return false;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to load game save: {exception}");

                data = null;
                DeleteSave();
                return false;
            }
        }

        public void DeleteSave()
        {
            if (File.Exists(_savePath))
                File.Delete(_savePath);
        }

        private static bool IsValid(GameSaveData data)
        {
            if (data == null
                || data.SaveVersion != GameSaveData.CurrentSaveVersion
                || data.Lives <= 0
                || data.Score < 0
                || data.Enemies == null
                || data.HasPlayer != (data.Player != null))
            {
                return false;
            }

            if (data.HasPlayer && !IsValidUnit(data.Player))
                return false;

            foreach (var enemy in data.Enemies)
            {
                if (!IsValidUnit(enemy))
                    return false;
            }

            return true;
        }

        private static bool IsValidUnit(UnitSaveData data)
        {
            return data != null
                && IsFinite(data.PositionX)
                && IsFinite(data.PositionY)
                && IsFinite(data.Rotation);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
