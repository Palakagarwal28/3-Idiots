using UnityEngine;

namespace ShadowForce.Core
{
    /// <summary>
    /// Independent volume-controlled audio manager for music, rain/city ambience, and SFX.
    /// Gracefully skips playback when AudioClips are not yet assigned.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Optional Clips (assign in Phase 7)")]
        [SerializeField] private AudioClip menuMusicClip;
        [SerializeField] private AudioClip rainAmbienceClip;
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip radioChirpClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            ApplySavedVolumes();
            if (menuMusicClip != null && musicSource != null)
            {
                musicSource.clip = menuMusicClip;
                musicSource.loop = true;
                musicSource.Play();
            }
            if (rainAmbienceClip != null && ambienceSource != null)
            {
                ambienceSource.clip = rainAmbienceClip;
                ambienceSource.loop = true;
                ambienceSource.Play();
            }
        }

        public void ApplySavedVolumes()
        {
            var d = SaveManager.Instance != null ? SaveManager.Instance.Data : new PlayerSaveData();
            AudioListener.volume = Mathf.Clamp01(d.masterVolume);
            if (musicSource != null) musicSource.volume = Mathf.Clamp01(d.musicVolume);
            if (ambienceSource != null) ambienceSource.volume = Mathf.Clamp01(d.ambienceVolume);
            if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(d.sfxVolume);
        }

        public void SetMasterVolume(float v) { if (SaveManager.Instance != null) { SaveManager.Instance.Data.masterVolume = v; SaveManager.Instance.Save(); } ApplySavedVolumes(); }
        public void SetMusicVolume(float v) { if (SaveManager.Instance != null) { SaveManager.Instance.Data.musicVolume = v; SaveManager.Instance.Save(); } ApplySavedVolumes(); }
        public void SetAmbienceVolume(float v) { if (SaveManager.Instance != null) { SaveManager.Instance.Data.ambienceVolume = v; SaveManager.Instance.Save(); } ApplySavedVolumes(); }
        public void SetSfxVolume(float v) { if (SaveManager.Instance != null) { SaveManager.Instance.Data.sfxVolume = v; SaveManager.Instance.Save(); } ApplySavedVolumes(); }

        public void PlayUiClick() => PlaySfx(uiClickClip);
        public void PlayRadioChirp() => PlaySfx(radioChirpClip);

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }
    }
}
