using System.Collections;
using TMPro;
using UnityEngine;
using ShadowForce.Core;
using ShadowForce.Missions;

namespace ShadowForce.UI
{
    /// <summary>
    /// Orchestrates Splash, Animated Main Menu, Mission Selection, HUD, and Pause/Info panels.
    /// Palette: #080B12 bg | #101827 panel | #00B7FF neon blue | #FF334F red | #25D98B green
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Screen Panels (CanvasGroup)")]
        [SerializeField] private CanvasGroup splashPanel;
        [SerializeField] private CanvasGroup mainMenuPanel;
        [SerializeField] private CanvasGroup missionSelectPanel;
        [SerializeField] private CanvasGroup infoModalPanel;
        [SerializeField] private CanvasGroup hudPanel;
        [SerializeField] private CanvasGroup pausePanel;

        [Header("Main Menu Sequential Entrance")]
        [SerializeField] private RectTransform titleTransform;
        [SerializeField] private RectTransform[] menuButtons;

        [Header("Mission Select List")]
        [SerializeField] private Transform missionCardsContainer;
        [SerializeField] private MissionCardUI missionCardPrefab;

        [Header("Info Modal (Placeholders for Phases 4–7)")]
        [SerializeField] private TMP_Text infoTitleText;
        [SerializeField] private TMP_Text infoBodyText;

        [Header("Mobile Controls Root")]
        [SerializeField] private GameObject touchControlsRoot;

        [Header("Timings")]
        [SerializeField] private float splashDuration = 1.6f;
        [SerializeField] private float fadeDuration = 0.28f;

        private void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleStateChanged;

            if (touchControlsRoot != null && InputManager.Instance != null)
                touchControlsRoot.SetActive(InputManager.Instance.UseTouchControls);

            if (splashPanel != null && mainMenuPanel != null)
                StartCoroutine(PlaySplashToMenu());
            else if (mainMenuPanel != null)
                OpenMainMenu();

            PopulateMissionCards();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        private IEnumerator PlaySplashToMenu()
        {
            SetInstant(splashPanel, true);
            SetInstant(mainMenuPanel, false);
            SetInstant(missionSelectPanel, false);
            SetInstant(infoModalPanel, false);
            yield return new WaitForSecondsRealtime(splashDuration);
            yield return StartCoroutine(UIAnimator.FadeCanvasGroup(splashPanel, 1f, 0f, fadeDuration, false));
            OpenMainMenu();
        }

        public void OpenMainMenu()
        {
            AudioManager.Instance?.PlayUiClick();
            GameManager.Instance?.SetState(GameState.MainMenu);
            if (missionSelectPanel != null) StartCoroutine(UIAnimator.FadeCanvasGroup(missionSelectPanel, missionSelectPanel.alpha, 0f, fadeDuration, false));
            if (infoModalPanel != null) StartCoroutine(UIAnimator.FadeCanvasGroup(infoModalPanel, infoModalPanel.alpha, 0f, fadeDuration, false));
            if (mainMenuPanel != null)
            {
                StartCoroutine(UIAnimator.FadeCanvasGroup(mainMenuPanel, 0f, 1f, fadeDuration, true));
                if (titleTransform != null) StartCoroutine(UIAnimator.ScalePop(titleTransform, 0.85f, 1f, 0.45f));
                if (menuButtons != null)
                {
                    for (int i = 0; i < menuButtons.Length; i++)
                        StartCoroutine(UIAnimator.SlideIn(menuButtons[i], new Vector2(-42f, 0f), 0.32f, i * 0.06f));
                }
            }
        }

        public void OpenMissionSelect()
        {
            AudioManager.Instance?.PlayUiClick();
            GameManager.Instance?.SetState(GameState.MissionSelect);
            if (mainMenuPanel != null) StartCoroutine(UIAnimator.FadeCanvasGroup(mainMenuPanel, mainMenuPanel.alpha, 0f, fadeDuration, false));
            if (missionSelectPanel != null) StartCoroutine(UIAnimator.FadeCanvasGroup(missionSelectPanel, 0f, 1f, fadeDuration, true));
            PopulateMissionCards();
        }

        public void OpenTraining() => GameManager.Instance?.LoadCityPatrol();

        public void OpenInvestigationInfo() => ShowInfo("INVESTIGATION LAB", "Missing Person & Cybercrime evidence boards unlock in Phase 4. All 7 missions can be previewed in START MISSION.");
        public void OpenCityOpsInfo() => ShowInfo("CITY OPERATIONS", "Live patrol dispatch, flood routing, and crowd-safety planning unlock across Phases 2–4.");
        public void OpenSolutionLabInfo() => ShowInfo("SOLUTION LAB", "Aggregated anonymized strategy charts & hypothetical outcome comparisons arrive in Phase 5.\n\nNote: Game results are hypotheses, not proof of real-world policing outcomes.");
        public void OpenProfileInfo()
        {
            var d = SaveManager.Instance != null ? SaveManager.Instance.Data : new PlayerSaveData();
            ShowInfo("PLAYER PROFILE", $"Callsign: {d.callsign}\nLevel: {d.playerLevel}\nExperience: {d.experience} XP\nMissions Completed: {d.completedMissionIds.Count} / 7");
        }
        public void OpenSettingsInfo() => ShowInfo("SETTINGS", "Independent Audio, Graphics, Controls, Accessibility, and Language sliders wire cleanly to SaveManager & AudioManager in Phase 7.");

        public void CloseInfoModal()
        {
            AudioManager.Instance?.PlayUiClick();
            if (infoModalPanel != null)
                StartCoroutine(UIAnimator.FadeCanvasGroup(infoModalPanel, infoModalPanel.alpha, 0f, 0.2f, false));
        }

        public void OnPauseClicked() => GameManager.Instance?.TogglePause();
        public void OnReturnToMenuClicked() => GameManager.Instance?.LoadMainMenu();

        private void ShowInfo(string title, string body)
        {
            AudioManager.Instance?.PlayUiClick();
            if (infoTitleText != null) infoTitleText.text = title;
            if (infoBodyText != null) infoBodyText.text = body;
            if (infoModalPanel != null)
                StartCoroutine(UIAnimator.FadeCanvasGroup(infoModalPanel, 0f, 1f, 0.22f, true));
        }

        private void PopulateMissionCards()
        {
            if (missionCardsContainer == null || missionCardPrefab == null || MissionManager.Instance == null) return;
            foreach (Transform child in missionCardsContainer) Destroy(child.gameObject);
            foreach (var mission in MissionManager.Instance.Missions)
            {
                var card = Instantiate(missionCardPrefab, missionCardsContainer);
                card.Bind(mission, MissionManager.Instance.IsUnlocked(mission), m => MissionManager.Instance.SelectAndLaunch(m));
            }
        }

        private void HandleStateChanged(GameState state)
        {
            if (pausePanel != null)
                pausePanel.gameObject.SetActive(state == GameState.Paused);
            if (hudPanel != null)
                hudPanel.gameObject.SetActive(state == GameState.Playing || state == GameState.Paused);
        }

        private static void SetInstant(CanvasGroup cg, bool visible)
        {
            if (cg == null) return;
            cg.alpha = visible ? 1f : 0f;
            cg.interactable = visible;
            cg.blocksRaycasts = visible;
            cg.gameObject.SetActive(visible);
        }
    }
}
