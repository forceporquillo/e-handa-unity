using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [Header("Level Settings")]
    public string unlockKey;     // e.g., "Level2_unlocked"
    public string sceneName;     // Scene to load when clicked

    [Header("UI References")]
    public Button levelButton;   // Assign the Button in inspector

    void Start()
    {
        if (levelButton == null)
        {
            levelButton = GetComponent<Button>();
            if (levelButton == null)
            {
                Debug.LogError("Button component missing!");
                return;
            }
        }

        // Check unlock status
        int unlocked = PlayerPrefs.GetInt(unlockKey, 0);
        levelButton.interactable = unlocked == 1;

        // Optional: gray out locked buttons
        // Fade out locked buttons by adjusting alpha
        Color c = levelButton.image.color;
        c.a = unlocked == 1 ? 1f : 0.9f;  // 50% alpha if locked
        levelButton.image.color = c;

        // Add click listener only if unlocked
        if (unlocked == 1)
            levelButton.onClick.AddListener(OnLevelClicked);

        Debug.Log($"{gameObject.name} → Key: {unlockKey} → Unlocked: {unlocked}");
    }

    void OnLevelClicked()
    {
        Debug.Log("Loading level: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }
}
