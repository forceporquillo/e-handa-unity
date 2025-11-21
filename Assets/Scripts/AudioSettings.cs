using UnityEngine;

[System.Serializable]
public class AudioSettings
{
    public int musicVolume; // 10–100
    public int sfxVolume;   // 10–100

    public AudioSettings(int musicVolume = 100, int sfxVolume = 100)
    {
        this.musicVolume = musicVolume;
        this.sfxVolume = sfxVolume;
    }
}