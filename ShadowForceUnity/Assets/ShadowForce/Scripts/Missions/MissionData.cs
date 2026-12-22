using System.Collections.Generic;
using UnityEngine;

namespace ShadowForce.Missions
{
    public enum MissionCategory
    {
        TrafficCrisis,
        MissingPerson,
        EmergencyRescue,
        Cybercrime,
        CrowdSafety,
        PublicTrust,
        PoliceWorkload
    }

    /// <summary>
    /// ScriptableObject defining one mission card and metadata.
    /// Create assets via: Assets > Create > Shadow Force > Mission Data
    /// </summary>
    [CreateAssetMenu(fileName = "MissionData", menuName = "Shadow Force/Mission Data", order = 1)]
    public class MissionData : ScriptableObject
    {
        public string missionId = "M01_TRAFFIC";
        public string title = "Traffic Crisis";
        public MissionCategory category = MissionCategory.TrafficCrisis;
        public string location = "Central Crossing";
        [Range(1, 5)] public int difficulty = 1;
        [TextArea(2, 4)] public string scenarioSummary;
        public List<string> objectives = new List<string>();
        public int xpReward = 150;
        public string sceneName = "02_CityPatrol";
        public Color accentColor = new Color(0f, 0.718f, 1f, 1f); // #00B7FF
        public bool unlockedByDefault = false;
    }
}
