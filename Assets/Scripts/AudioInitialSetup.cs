using UnityEngine;
using TMPro;

public class AudioInitialSetupManager : MonoBehaviour
{
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    [Header("UI Texts")]
    public TMP_Text musicVolumeText;
    public TMP_Text sfxVolumeText;

    private AudioSettings settings;

    private void Start()
    {
        LoadSettings();
    }

    public void LoadSettings()
    {
        int music = PlayerPrefs.HasKey(MUSIC_VOLUME_KEY) ? PlayerPrefs.GetInt(MUSIC_VOLUME_KEY) : 100;
        int sfx = PlayerPrefs.HasKey(SFX_VOLUME_KEY) ? PlayerPrefs.GetInt(SFX_VOLUME_KEY) : 100;

        Debug.Log($"Audio loaded: Music={music}, SFX={sfx}");

        if (musicVolumeText != null)
            musicVolumeText.text = music.ToString();

        if (sfxVolumeText != null)
            sfxVolumeText.text = sfx.ToString();
    }
}
