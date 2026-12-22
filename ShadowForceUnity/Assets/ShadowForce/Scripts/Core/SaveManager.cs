using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ShadowForce.Core
{
    [Serializable]
    public class PlayerSaveData
    {
        public string callsign = "Officer-01";
        public int experience = 0;
        public int playerLevel = 1;
        public List<string> unlockedMissionIds = new List<string> { "M01_TRAFFIC" };
        public List<string> completedMissionIds = new List<string>();
        public float masterVolume = 0.9f;
        public float musicVolume = 0.55f;
        public float ambienceVolume = 0.65f;
        public float sfxVolume = 0.85f;
        public bool reducedMotion = false;
    }

    /// <summary>
    /// Handles safe local JSON persistence on Android and Windows PC.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }
        public PlayerSaveData Data { get; private set; } = new PlayerSaveData();

        private string SavePath => Path.Combine(Application.persistentDataPath, "shadowforce_save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                {
                    Data = new PlayerSaveData();
                    Save();
                    return;
                }
                string json = File.ReadAllText(SavePath);
                Data = JsonUtility.FromJson<PlayerSaveData>(json) ?? new PlayerSaveData();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveManager] Failed to load save, using defaults: {ex.Message}");
                Data = new PlayerSaveData();
            }
        }

        public void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(Data, true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveManager] Failed to save progress: {ex.Message}");
            }
        }

        public void AddExperience(int xp)
        {
            if (xp <= 0) return;
            Data.experience += xp;
            Data.playerLevel = Mathf.Max(1, 1 + (Data.experience / 250));
            Save();
        }

        public void ResetProgress()
        {
            Data = new PlayerSaveData();
            Save();
        }
    }
}
