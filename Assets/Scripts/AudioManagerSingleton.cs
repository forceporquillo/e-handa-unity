using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioButton : MonoBehaviour
{
    public enum AudioAction { MusicIncrease, MusicDecrease, SFXIncrease, SFXDecrease }
    public AudioAction action;

    public TMP_Text text;    // assign once in inspector

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        var manager = AudioSettingsManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("AudioSettingsManager instance not found!");
            return;
        }

        switch (action)
        {
            case AudioAction.MusicIncrease: manager.MusicIncrease(); manager.UpdateVolumeText(text, true); break;
            case AudioAction.MusicDecrease: manager.MusicDecrease(); manager.UpdateVolumeText(text, true); break;
            case AudioAction.SFXIncrease: manager.SFXIncrease(); manager.UpdateVolumeText(text, false); break;
            case AudioAction.SFXDecrease: manager.SFXDecrease(); manager.UpdateVolumeText(text, false); break;
        }
    }
}
