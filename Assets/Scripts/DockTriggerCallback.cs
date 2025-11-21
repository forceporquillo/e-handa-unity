using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CollisionUnlockCallback : MonoBehaviour
{
    [Header("References")]
   // public DockTriggerController unlockTrigger;   // NEW: reference to CollisionUnlockTrigger
    public ClockTimer clockTimer;                 // Timer reference
    public GameObject verdict;                    // Root Verdict Panel

    [Header("Stars")]
    public Texture threeStars;
    public Texture twoStars;
    public Texture oneStar;
    public RawImage starImage;                    // RawImage inside verdict panel

    [Header("UI to Hide")]
    public GameObject joystickCanvas;
    public GameObject playPauseCanvas;

    private CanvasGroup verdictCanvasGroup;

    void Start()
    {
        // Setup CanvasGroup (same logic)
        verdictCanvasGroup = verdict.GetComponent<CanvasGroup>();
        if (verdictCanvasGroup == null)
            verdictCanvasGroup = verdict.AddComponent<CanvasGroup>();

        verdictCanvasGroup.alpha = 0f;
        verdictCanvasGroup.interactable = false;
        verdictCanvasGroup.blocksRaycasts = false;

        verdict.SetActive(false);

        // Subscribe to callback (IDENTICAL logic)
       // unlockTrigger.OnUnlocked += OnUnlockedCallback;

        Debug.Log("[CollisionUnlockCallback] Callback subscribed to CollisionUnlockTrigger.OnUnlocked");
    }

    public void OnUnlockedCallback()
    {
        Debug.Log("[CollisionUnlockCallback] Unlock trigger activated! Processing verdict...");

        if (playPauseCanvas != null)
        {
            playPauseCanvas.SetActive(false);
            Debug.Log("[CollisionUnlockCallback] playPauseCanvas hidden");
        }

        // Stop timer
        clockTimer.PauseTimer();
        float totalTime = clockTimer.GetTotalTime();

        Debug.Log("[CollisionUnlockCallback] Total time recorded: " + totalTime);

        if (joystickCanvas != null)
        {
            joystickCanvas.SetActive(false);
            Debug.Log("[CollisionUnlockCallback] joystickCanvas hidden");
        }

        // Determine stars (IDENTICAL logic)
        if (totalTime <= 20f)
        {
            starImage.texture = threeStars;
            Debug.Log("[CollisionUnlockCallback] Awarded 3 stars!");
        }
        else if (totalTime <= 25f)
        {
            starImage.texture = twoStars;
            Debug.Log("[CollisionUnlockCallback] Awarded 2 stars!");
        }
        else
        {
            starImage.texture = oneStar;
            Debug.Log("[CollisionUnlockCallback] Awarded 1 star!");
        }

        // Fade show verdict (IDENTICAL)
        StartCoroutine(ShowCanvasWithFade(verdictCanvasGroup, 1f, 0.5f));
    }

    IEnumerator ShowCanvasWithFade(CanvasGroup cg, float duration, float delay)
    {
        Debug.Log("[CollisionUnlockCallback] Preparing to show verdict panel...");

        yield return new WaitForSeconds(delay);

        cg.gameObject.SetActive(true);
        cg.interactable = true;
        cg.blocksRaycasts = true;
        Debug.Log("[CollisionUnlockCallback] Verdict panel activated.");

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        cg.alpha = 1f;
        Debug.Log("[CollisionUnlockCallback] Verdict panel fully visible.");
    }
}
