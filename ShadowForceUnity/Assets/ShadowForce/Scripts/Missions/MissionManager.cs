using System;
using System.Collections.Generic;
using UnityEngine;
using ShadowForce.Core;

namespace ShadowForce.Missions
{
    /// <summary>
    /// Holds all 7 Shadow Force mission definitions and launches the chosen mission.
    /// Provides runtime defaults when ScriptableObject assets have not been created yet.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        [SerializeField] private List<MissionData> configuredMissions = new List<MissionData>();

        public IReadOnlyList<MissionData> Missions => _runtimeMissions;
        public MissionData SelectedMission { get; private set; }
        public event Action<MissionData> OnMissionSelected;

        private readonly List<MissionData> _runtimeMissions = new List<MissionData>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildMissionList();
        }

        private void BuildMissionList()
        {
            _runtimeMissions.Clear();
            if (configuredMissions != null && configuredMissions.Count > 0)
            {
                _runtimeMissions.AddRange(configuredMissions);
                return;
            }

            // Built-in defaults so Phase 1 Mission Select works immediately
            _runtimeMissions.Add(CreateFallback("M01_TRAFFIC", "Traffic Crisis", MissionCategory.TrafficCrisis, "Sector 4 Crossing", 1,
                "Congestion and a lane crash block emergency vehicles during rush hour.", 150, new Color(0f, 0.718f, 1f), true,
                "Assess intersection", "Protect civilians", "Open ambulance corridor", "Evaluate flow plan"));

            _runtimeMissions.Add(CreateFallback("M02_MISSING", "Missing Person", MissionCategory.MissingPerson, "Old Transit Hub", 2,
                "A citizen disappeared before sunset. Gather clues and compare witness statements.", 180, new Color(0.145f, 0.851f, 0.545f), true,
                "Collect clues", "Interview witnesses", "Spot inconsistencies", "Submit report"));

            _runtimeMissions.Add(CreateFallback("M03_RESCUE", "Emergency Rescue", MissionCategory.EmergencyRescue, "Riverside Ward", 3,
                "Rising floodwater strands residents. Allocate vehicles and plan safe evacuation routes.", 210, new Color(1f, 0.2f, 0.31f), false,
                "Identify civilians", "Plan safe route", "Manage limited vehicles", "Prioritize vulnerable people"));

            _runtimeMissions.Add(CreateFallback("M04_CYBER", "Cybercrime", MissionCategory.Cybercrime, "North Tech District", 3,
                "A fictional online fraud ring targets residents with urgent payment links.", 220, new Color(0f, 0.718f, 1f), false,
                "Review scam reports", "Flag suspicious transfers", "Connect evidence", "Protect victim data"));

            _runtimeMissions.Add(CreateFallback("M05_CROWD", "Crowd Safety", MissionCategory.CrowdSafety, "Unity Festival Plaza", 4,
                "A major festival nears capacity while one main exit is obstructed.", 240, new Color(1f, 0.2f, 0.31f), false,
                "Monitor density", "Clear blocked exit", "Keep emergency access", "Guide calm outflow"));

            _runtimeMissions.Add(CreateFallback("M06_TRUST", "Public Trust", MissionCategory.PublicTrust, "Harbor Market", 2,
                "Citizens report a dispute and feel unheard. Listen carefully and resolve peacefully.", 190, new Color(0.145f, 0.851f, 0.545f), false,
                "Listen to complaints", "Gather facts", "Communicate respectfully", "Mediate fair resolution"));

            _runtimeMissions.Add(CreateFallback("M07_WORKLOAD", "Police Workload", MissionCategory.PoliceWorkload, "Precinct 09", 4,
                "Limited officers face urgent calls, verifications, and stacked paperwork.", 250, new Color(0.53f, 0.58f, 0.66f), false,
                "Prioritize urgent cases", "Allocate officers", "Reduce paperwork delay", "Maintain service quality"));
        }

        private MissionData CreateFallback(string id, string title, MissionCategory cat, string loc, int diff, string summary, int xp, Color col, bool unlocked, params string[] objs)
        {
            var m = ScriptableObject.CreateInstance<MissionData>();
            m.missionId = id;
            m.title = title;
            m.category = cat;
            m.location = loc;
            m.difficulty = diff;
            m.scenarioSummary = summary;
            m.xpReward = xp;
            m.accentColor = col;
            m.unlockedByDefault = unlocked;
            m.objectives = new List<string>(objs);
            return m;
        }

        public bool IsUnlocked(MissionData mission)
        {
            if (mission == null) return false;
            if (mission.unlockedByDefault) return true;
            return SaveManager.Instance != null && SaveManager.Instance.Data.unlockedMissionIds.Contains(mission.missionId);
        }

        public void SelectAndLaunch(MissionData mission)
        {
            if (mission == null) return;
            SelectedMission = mission;
            OnMissionSelected?.Invoke(mission);
            AudioManager.Instance?.PlayRadioChirp();
            GameManager.Instance?.LoadCityPatrol();
        }
    }
}
