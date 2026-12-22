using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShadowForce.Core
{
    public enum GameState
    {
        Splash,
        MainMenu,
        MissionSelect,
        Playing,
        Paused,
        Decision,
        Results
    }

    /// <summary>
    /// Central lifecycle and state manager for Shadow Force: City Under Pressure.
    /// Keeps mobile and PC framerate/pause rules consistent across scenes.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "01_MainMenu";
        [SerializeField] private string cityPatrolScene = "02_CityPatrol";

        [Header("Performance")]
        [SerializeField] private int mobileTargetFps = 60;
        [SerializeField] private bool preventScreenSleepOnMobile = true;

        public GameState CurrentState { get; private set; } = GameState.Splash;
        public event Action<GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            ApplyPlatformDefaults();
        }

        private void ApplyPlatformDefaults()
        {
#if UNITY_ANDROID || UNITY_IOS
            Application.targetFrameRate = mobileTargetFps;
            QualitySettings.vSyncCount = 0;
            if (preventScreenSleepOnMobile)
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
#else
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 1;
#endif
        }

        public void SetState(GameState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Paused || newState == GameState.Decision) ? 0f : 1f;
            OnStateChanged?.Invoke(newState);
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
                SetState(GameState.Paused);
            else if (CurrentState == GameState.Paused)
                SetState(GameState.Playing);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SetState(GameState.MainMenu);
            if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
                SceneManager.LoadScene(mainMenuScene);
            else
                Debug.LogWarning($"[GameManager] Scene '{mainMenuScene}' is not in Build Settings yet.");
        }

        public void LoadCityPatrol()
        {
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            if (Application.CanStreamedLevelBeLoaded(cityPatrolScene))
                SceneManager.LoadScene(cityPatrolScene);
            else
                Debug.LogWarning($"[GameManager] Scene '{cityPatrolScene}' is not in Build Settings yet.");
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
