using UnityEngine;
using UnityEngine.UI;
using System;

public class DockTriggerController : MonoBehaviour
{
    [Header("UI Button")]
    public Button actionButton;
    public Sprite actionSprite;

    [Header("Level Keys")]
    public string currentLevelKey;
    public string nextLevelKey;

    private Image buttonImage;
    private GameObject targetObject;

    public CollisionUnlockCallback callback;

    void Start()
    {
        if (actionButton == null)
        {
            Debug.LogError("[CollisionUnlockTrigger] Action button is NOT assigned!");
            return;
        }

        buttonImage = actionButton.GetComponent<Image>();
        actionButton.gameObject.SetActive(false);

        actionButton.onClick.AddListener(OnButtonPressed);
    }

    // Detect entering trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"[ShowButtonTrigger] OnTriggerEnter2D → collided with: {collision.name}");

        // OPTIONAL: Collision for specific objects only
        if (!collision.CompareTag("Player")) return;

        Debug.Log("Player entered trigger");
        targetObject = collision.gameObject;
        ShowButton();

        Debug.Log("[CollisionUnlockTrigger] Player entered unlock trigger: " + targetObject.name);
    }

    // Detect leaving trigger
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == targetObject)
        {
            HideButton();
            targetObject = null;

            Debug.Log("[CollisionUnlockTrigger] Player exited trigger.");
        }
    }

    void ShowButton()
    {
        actionButton.gameObject.SetActive(true);
        if (actionSprite != null)
            buttonImage.sprite = actionSprite;
    }

    void HideButton()
    {
        if (buttonImage == null)
            return;

        if (actionButton.gameObject.activeSelf)
            Debug.Log("Hiding UI button.");

        actionButton.gameObject.SetActive(false);
    }

    void OnButtonPressed()
    {
        if (targetObject == null) return;

        Debug.Log("[CollisionUnlockTrigger] Action pressed for: " + targetObject.name);

        // Call custom action (optional)
        Debug.Log(">>> INVOKING EVENT NOW...");
        callback.OnUnlockedCallback();

        // Default behavior: unlock next level
        UnlockNextLevel();

        // Optional: hide target object after interaction
        // targetObject.SetActive(false);

        HideButton();
    }

    // Save progress
    void UnlockNextLevel()
    {
        Debug.Log(
            $"[CollisionUnlockTrigger] Unlocking Next Level...\n" +
            $"Completed: {currentLevelKey}\nUnlocking: {nextLevelKey}"
        );

        PlayerPrefs.SetInt(currentLevelKey + "_completed", 1);
        PlayerPrefs.SetInt(nextLevelKey + "_unlocked", 1);
        PlayerPrefs.Save();

        Debug.Log("[CollisionUnlockTrigger] Progress Saved!");
    }
}
