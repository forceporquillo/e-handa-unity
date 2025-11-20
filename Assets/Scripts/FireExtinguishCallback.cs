using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FireExtinguishCallback : MonoBehaviour
{
    [Header("References")]
    public FireExtinguisherController extinguisherController;
    public ClockTimer clockTimer;
    public GameObject verdict; // Root Canvas (Canvas → Panel → Image)

    public Texture threeStars;       // Sprite for 3 stars
    public Texture twoStars;         // Sprite for 2 stars
    public Texture oneStar;          // Sprite for 1 star (optional)
    public RawImage starImage;         // Image component under Panel

    public GameObject joystickCanvas; // The joystick Canvas to hide
    public GameObject playPauseCanvas;

    private CanvasGroup verdictCanvasGroup;

    void Start()
    {
        // Get or add CanvasGroup for fading
        verdictCanvasGroup = verdict.GetComponent<CanvasGroup>();
        if (verdictCanvasGroup == null)
            verdictCanvasGroup = verdict.AddComponent<CanvasGroup>();

        // Initially hide the verdict Canvas
        verdictCanvasGroup.alpha = 0f;
        verdictCanvasGroup.interactable = false;
        verdictCanvasGroup.blocksRaycasts = false;
        verdict.SetActive(false);

        // Subscribe to extinguisher callback
        extinguisherController.onFireExtinguished += FireExtinguishedCallback;
    }

    void FireExtinguishedCallback(GameObject fire)
    {
        playPauseCanvas.SetActive(false);
        float totalTime = clockTimer.GetTotalTime();

        clockTimer.PauseTimer(); // Stop the timer
        Debug.Log("Total time: " + totalTime);

        if (joystickCanvas != null)
            joystickCanvas.SetActive(false);

        if (totalTime <= 15f)
        {
            starImage.texture = threeStars;
            Debug.Log("Award 3 stars!");
        }
        else if (totalTime <= 20f)
        {
            starImage.texture = twoStars;
            Debug.Log("Award 2 stars!");
        }
        else
        {
            starImage.texture = oneStar;
            Debug.Log("Award 1 star!");
        }

        // Show the verdict Canvas with fade
        StartCoroutine(ShowCanvasWithFade(verdictCanvasGroup, 1f, 0.5f));
    }

    IEnumerator ShowCanvasWithFade(CanvasGroup cg, float duration, float delay)
    {
        // Wait for optional delay
        yield return new WaitForSeconds(delay);

        // Activate Canvas
        cg.gameObject.SetActive(true);
        cg.interactable = true;
        cg.blocksRaycasts = true;

        float elapsed = 0f;

        // Gradually fade in
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        cg.alpha = 1f; // ensure fully visible
    }
}
