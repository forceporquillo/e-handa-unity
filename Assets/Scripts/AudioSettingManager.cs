using UnityEngine;
using TMPro;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("UI Text")]
    public TMP_Text musicText; // Assign your MusicVolumeText here
    public TMP_Text sfxText;   // Assign your SFXVolumeText here

    [Header("Settings")]
    public int step = 10; // Amount to increase/decrease per button press

    public AudioSettings settings;

    [Header("Audio")]
    public AudioSource musicSource; // Persistent music audio

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    public static AudioSettingsManager Instance;

    void Awake()
    {
        Debug.Log($"[AudioSettingsManager::Awake] Awake called on object: {gameObject.name}");

        if (Instance != null && Instance != this)
        {
            Debug.LogWarning(
                $"[AudioSettingsManager::Awake] Duplicate instance detected! " +
                $"Existing Instance: {Instance.gameObject.name}, " +
                $"This Instance: {gameObject.name}. DESTROYING this instance."
            );

            Destroy(gameObject);
            return;
        }

        Instance = this;
        Debug.Log($"[AudioSettingsManager::Awake] Instance set to: {gameObject.name}");

        DontDestroyOnLoad(gameObject);
        Debug.Log($"[AudioSettingsManager::Awake] Marked {gameObject.name} as DontDestroyOnLoad.");
    }

    #region Button Functions
    public void MusicIncrease()
    {
        settings.musicVolume = Mathf.Clamp(settings.musicVolume + step, 10, 100);
        SaveSettings();
    }

    public void MusicDecrease()
    {
        settings.musicVolume = Mathf.Clamp(settings.musicVolume - step, 10, 100);
        SaveSettings();
    }

    public void SFXIncrease()
    {
        settings.sfxVolume = Mathf.Clamp(settings.sfxVolume + step, 10, 100);
        SaveSettings();
    }

    public void SFXDecrease()
    {
        settings.sfxVolume = Mathf.Clamp(settings.sfxVolume - step, 10, 100);
        SaveSettings();
    }
    #endregion

    #region Save/Load
    public void SaveSettings()
    {
        PlayerPrefs.SetInt(MUSIC_VOLUME_KEY, settings.musicVolume);
        PlayerPrefs.SetInt(SFX_VOLUME_KEY, settings.sfxVolume);
        PlayerPrefs.Save();
        Debug.Log($"Audio saved: Music={settings.musicVolume}, SFX={settings.sfxVolume}");
        ApplyVolumes();
    }

    public void LoadSettings()
    {
        int music = PlayerPrefs.HasKey(MUSIC_VOLUME_KEY) ? PlayerPrefs.GetInt(MUSIC_VOLUME_KEY) : 100;
        int sfx = PlayerPrefs.HasKey(SFX_VOLUME_KEY) ? PlayerPrefs.GetInt(SFX_VOLUME_KEY) : 100;

        settings = new AudioSettings(music, sfx);
        Debug.Log($"Audio loaded: Music={settings.musicVolume}, SFX={settings.sfxVolume}");
    }
    #endregion

    #region Update UI
    public void UpdateVolumeText(TMP_Text targetText, bool isMusic)
    {
        if (targetText == null) return;

        if (isMusic)
            targetText.text = settings.musicVolume.ToString();
        else
            targetText.text = settings.sfxVolume.ToString();
    }
    #endregion

    #region Apply Volumes
    public void ApplyVolumes()
    {
        // Music
        if (musicSource != null)
        {
            musicSource.volume = settings.musicVolume / 100f;
            Debug.Log($"[AudioSettingsManager] ApplyVolumes called. MusicVolume={settings.musicVolume}, MusicSourceVolume={musicSource.volume}");
        }
        else
        {
            Debug.LogWarning("[AudioSettingsManager] ApplyVolumes called but musicSource is null!");
        }
    }
    #endregion

    public void StartMusic()
    {
        if (Instance == null)
        {
            Debug.LogWarning("[AudioSettingsManager] Instance is null! Cannot start music yet.");
            return;
        }

        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
            ApplyVolumes();
            Debug.Log($"[AudioSettingsManager] Music started in scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}, Volume: {settings.musicVolume}");
        }
        else
        {
            Debug.Log("[AudioSettingsManager] Music already playing or AudioSource missing.");
        }
    }
}