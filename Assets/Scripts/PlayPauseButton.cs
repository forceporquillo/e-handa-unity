using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class PlayPauseButton : MonoBehaviour
{
    [Header("Button Settings")]
    public Button button;
    public Sprite playSprite;     // Icon for Play
    public Sprite pauseSprite;    // Icon for Pause
    public Canvas targetCanvas;

    public NPCDialogTrigger sequencer;

    public GameObject blockPanel;
    public ClockTimer clockTimer;

    private bool isPlaying = true;

    void Start()
    {
        button.onClick.AddListener(TogglePlayPause);
        UpdateIcon();
        UpdateBlockPanel();
    }

    void TogglePlayPause()
    {
        isPlaying = !isPlaying;
        UpdateIcon();
        UpdateBlockPanel();

        if (isPlaying)
        {
            if (!sequencer.IsSequenceShowing())
            {
                Debug.Log("▶️ Sequence is not showing, resume timer...");
                clockTimer.ResumeTimer();
            }
            Debug.Log("▶️ Playing...");
        }
        else
        {
            Debug.Log("⏸️ Paused...");
            clockTimer.PauseTimer(); // Stop the timer
        }
            
    }

    void UpdateIcon()
    {
        Image img = button.GetComponent<Image>();
        if (img != null)
            img.sprite = isPlaying ? pauseSprite : playSprite;
    }

    public bool IsPlaying()
    {
        return isPlaying;
    }

    void UpdateBlockPanel()
    {
        if (targetCanvas != null)
        {
            // Hide canvas when paused, show when playing
            targetCanvas.gameObject.SetActive(isPlaying);
        }

        //if (joystick != null)
        //{
        //    if (isPlaying)
        //        joystick.EnableJoystick();
        //    else
        //        joystick.DisableJoystick();
        //}

        // Panel ON when paused, OFF when playing
        if (blockPanel != null)
            blockPanel.SetActive(!isPlaying);
    }
}
