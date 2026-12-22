using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ShadowForce.Missions;

namespace ShadowForce.UI
{
    /// <summary>
    /// Binds one MissionData ScriptableObject to a selectable UI card in Mission Selection.
    /// </summary>
    public class MissionCardUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text locationText;
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private Image accentBar;
        [SerializeField] private Button selectButton;
        [SerializeField] private GameObject lockOverlay;

        private MissionData _data;
        private Action<MissionData> _onClick;

        public void Bind(MissionData data, bool unlocked, Action<MissionData> onClick)
        {
            _data = data;
            _onClick = onClick;

            if (titleText != null) titleText.text = data.title.ToUpperInvariant();
            if (locationText != null) locationText.text = data.location;
            if (summaryText != null) summaryText.text = data.scenarioSummary;
            if (rewardText != null) rewardText.text = $"+{data.xpReward} XP";
            if (difficultyText != null) difficultyText.text = $"TIER {data.difficulty}";
            if (accentBar != null) accentBar.color = data.accentColor;
            if (lockOverlay != null) lockOverlay.SetActive(!unlocked);

            if (selectButton != null)
            {
                selectButton.interactable = unlocked;
                selectButton.onClick.RemoveAllListeners();
                selectButton.onClick.AddListener(HandleClick);
            }
        }

        private void HandleClick()
        {
            if (_data != null) _onClick?.Invoke(_data);
        }
    }
}
