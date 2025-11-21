using UnityEngine;
using TMPro;
using System.Collections;

public class NPCDialogTrigger : MonoBehaviour
{
    [Header("Joystick")]
    public Joystick joystick;
    [Header("Clock Timer")]
    public ClockTimer clockTimer;

    public FloodScaleController floodScaleController;

    [Header("UI Elements")]
    public GameObject dialogPanel;
    public GameObject avatar;            // Avatar object inside panel
    public GameObject bubble;
    public TMP_Text dialogText;
    [TextArea(3, 10)]
    public string[] initialDialogs;      // Initial sequence at scene start
    [TextArea(3, 10)]
    public string[] collisionDialogs;    // Dialog when player collides later
    public float typingSpeed = 0.05f;
    public float panelHideDelay = 2f;
    public Transform player;

    [Header("Initial Movement Trigger")]
    public bool triggerOnMove = true;
    public float moveThreshold = 0.2f;

    [Header("Countdown Settings")]
    public bool useCountdown = true;     // Enable countdown before initial dialog
    public int countdownTime = 3;        // Countdown duration in seconds
    public TMP_Text countdownText;

    public bool passThrough = false;
    private bool isSequenceShowing = false;

    private bool hasShownInitial = false;
    private bool hasShownCollision = false;
    private Vector3 lastPosition;
    private CanvasGroup panelCanvasGroup;

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player reference is missing!");
            enabled = false;
            return;
        }

        panelCanvasGroup = dialogPanel.GetComponent<CanvasGroup>();
        if (panelCanvasGroup == null)
            panelCanvasGroup = dialogPanel.AddComponent<CanvasGroup>();

        // Hide panel initially
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;

        lastPosition = player.position;

        dialogText.text = "";

        // Trigger initial sequence if desired
        if (triggerOnMove && !passThrough)
            StartCoroutine(CheckInitialMovement());
    }

    private IEnumerator CheckInitialMovement()
    {
        while (!hasShownInitial)
        {
            //float distance = Vector3.Distance(player.position, lastPosition);
            //Debug.Log("Move Distance " + distance);
            //if (distance > moveThreshold)
            //{
            //    hasShownInitial = true;
            //    yield return StartCoroutine(ShowDialogSequence(initialDialogs, true));
            //}
            yield return new WaitForSeconds(2.5f);
            hasShownInitial = true;
            yield return StartCoroutine(ShowDialogSequence(initialDialogs, true));
            lastPosition = player.position;
            yield return null;
        }
    }

    public void TriggerCollisionDialog()
    {
        if (hasShownCollision || passThrough) return;
        hasShownCollision = true;
        StartCoroutine(ShowDialogSequence(collisionDialogs, false));
    }

    private IEnumerator RunCountdown()
    {
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true); // make sure it’s visible
        }

        for (int i = countdownTime; i > 0; i--)
        {
            if (countdownText != null)
            {
                countdownText.text = i.ToString();
                countdownText.ForceMeshUpdate();
            }

            Debug.Log(i); // optional console log
            yield return new WaitForSeconds(1f);
        }

        panelCanvasGroup.alpha = 0f;

        if (countdownText != null)
            countdownText.text = "Start!";
        Debug.Log("GO!");

        yield return new WaitForSeconds(1f);

        clockTimer.StartTimer();

        if (countdownText != null)
            countdownText.text = "";

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    private IEnumerator ShowDialogSequence(string[] dialogs, bool isInitial)
    {
        isSequenceShowing = true;

        if (joystick != null)
            joystick.DisableJoystick();

        if (!isInitial)
        {
            clockTimer.PauseTimer();
        }

        // Show panel
        panelCanvasGroup.alpha = 1f;
        panelCanvasGroup.interactable = true;
        panelCanvasGroup.blocksRaycasts = true;
        if (avatar != null) avatar.SetActive(true);
        if (bubble != null) bubble.SetActive(true);

        // Type each message line by line
        for (int i = 0; i < dialogs.Length; i++)
        {
            bool isLast = (i == dialogs.Length - 1);
            yield return StartCoroutine(ShowMessage(dialogs[i], isLast));
        }

        // Wait before hiding
        yield return new WaitForSeconds(isInitial ? panelHideDelay : panelHideDelay / 2);

        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;

        if (avatar != null) avatar.SetActive(false);
        if (bubble != null) bubble.SetActive(false);

        if (isInitial && useCountdown && countdownTime > 0)
            yield return StartCoroutine(RunCountdown());

        // Hide panel
        panelCanvasGroup.alpha = 0f;

        if (!isInitial)
        {
            clockTimer.ResumeTimer();
        }

        if (joystick != null)
            joystick.EnableJoystick();


        if (!isInitial && floodScaleController != null)
            floodScaleController.StartSlowFlood();
    }

    private IEnumerator ShowMessage(string message, bool isLast)
    {
        dialogText.text = "";

        foreach (char c in message)
        {
            // Wait if game is paused
            //while (!clockTimer.IsRunning())
            //    yield return null;

            dialogText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        if (!isLast)
            yield return new WaitForSeconds(panelHideDelay);

        //if (!isLast)
        //{
        //    float timer = 0f;
        //    while (timer < panelHideDelay)
        //    {
        //        if (clockTimer.IsRunning())
        //            timer += Time.deltaTime;

        //        yield return null;
        //    }
        //}
    }

    public bool IsSequenceShowing() { return isSequenceShowing; }
}
