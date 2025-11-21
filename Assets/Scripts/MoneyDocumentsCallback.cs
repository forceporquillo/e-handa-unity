using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MoneyDocumentsCallback : MonoBehaviour
{
    [Header("References")]
    public ItemCollector itemCollector;   // NEW: Reference to your Money+Documents script
    public ClockTimer clockTimer;         // Timer reference
    public GameObject verdict;            // Root Verdict Panel

    [Header("Stars")]
    public Texture threeStars;
    public Texture twoStars;
    public Texture oneStar;
    public RawImage starImage;            // RawImage inside verdict panel

    [Header("UI to Hide")]
    public GameObject joystickCanvas;
    public GameObject playPauseCanvas;

    private CanvasGroup verdictCanvasGroup;

    void Start()
    {
        // Setup CanvasGroup
        verdictCanvasGroup = verdict.GetComponent<CanvasGroup>();
        if (verdictCanvasGroup == null)
            verdictCanvasGroup = verdict.AddComponent<CanvasGroup>();

        verdictCanvasGroup.alpha = 0f;
        verdictCanvasGroup.interactable = false;
        verdictCanvasGroup.blocksRaycasts = false;

        verdict.SetActive(false);

        // Subscribe to callback
        itemCollector.OnAllItemsCollected += AllItemsCollectedCallback;

        Debug.Log("[MoneyDocumentsCallback] Callback subscribed to ItemCollector.OnAllItemsCollected");
    }

    void AllItemsCollectedCallback()
    {
        Debug.Log("[MoneyDocumentsCallback] All items collected! Processing verdict...");

        if (playPauseCanvas != null)
        {
            playPauseCanvas.SetActive(false);
            Debug.Log("[MoneyDocumentsCallback] playPauseCanvas hidden");
        }

        // Stop the timer
        clockTimer.PauseTimer();
        float totalTime = clockTimer.GetTotalTime();

        Debug.Log("[MoneyDocumentsCallback] Total time recorded: " + totalTime);

        if (joystickCanvas != null)
        {
            joystickCanvas.SetActive(false);
            Debug.Log("[MoneyDocumentsCallback] joystickCanvas hidden");
        }

        // Determine star rating
        if (totalTime <= 15f)
        {
            starImage.texture = threeStars;
            Debug.Log("[MoneyDocumentsCallback] Awarded 3 stars!");
        }
        else if (totalTime <= 20f)
        {
            starImage.texture = twoStars;
            Debug.Log("[MoneyDocumentsCallback] Awarded 2 stars!");
        }
        else
        {
            starImage.texture = oneStar;
            Debug.Log("[MoneyDocumentsCallback] Awarded 1 star!");
        }

        // Fade verdict UI
        StartCoroutine(ShowCanvasWithFade(verdictCanvasGroup, 1f, 0.5f));
    }

    IEnumerator ShowCanvasWithFade(CanvasGroup cg, float duration, float delay)
    {
        Debug.Log("[MoneyDocumentsCallback] Preparing to show verdict panel...");

        yield return new WaitForSeconds(delay);

        cg.gameObject.SetActive(true);
        cg.interactable = true;
        cg.blocksRaycasts = true;
        Debug.Log("[MoneyDocumentsCallback] Verdict panel activated.");

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        cg.alpha = 1f;
        Debug.Log("[MoneyDocumentsCallback] Verdict panel fully visible.");
    }
}
