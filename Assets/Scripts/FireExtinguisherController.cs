using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class FireExtinguisherController : MonoBehaviour
{
    [Header("Player Settings")]
    public Transform player;
    public float interactRange = 2f;

    [Header("UI Button")]
    public Button actionButton;  // The Button (has Image component)
    public Sprite pickSprite;    // PNG for "Pick"
    public Sprite useSprite;     // PNG for "Use"

    public string currentLevelKey;
    public string nextLevelKey;

    private GameObject smoke;

    private bool hasExtinguisher = false;
    private GameObject targetObject;
    private Image buttonImage;

    public Action<GameObject> onFireExtinguished;

    void Start()
    {
        if (actionButton == null)
        {
            Debug.LogError("Assign actionButton in inspector!");
            return;
        }

        buttonImage = actionButton.GetComponent<Image>();
        if (buttonImage == null)
        {
            Debug.LogError("Button does not have an Image component!");
            return;
        }

        actionButton.gameObject.SetActive(false);
        Debug.Log("Button hidden at start.");

        HideAllSmoke();
        actionButton.onClick.AddListener(OnButtonPressed);

        onFireExtinguished += SpawnParticleEffect;
    }

    void HideAllSmoke()
    {
        // Find all objects tagged "Smoke"
        GameObject[] smokes = GameObject.FindGameObjectsWithTag("Smoke");

        foreach (var s in smokes)
        {
            this.smoke = s;
            s.SetActive(false);
        }

        Debug.Log("All smoke hidden at start.");
    }

    void Update()
    {
        CheckForInteraction();
    }

    void CheckForInteraction()
    {
        targetObject = null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, interactRange);
        foreach (var hit in hits)
        {
            if (!hasExtinguisher && hit.CompareTag("FireExtinguisher"))
            {
                targetObject = hit.gameObject;
                ShowButton(pickSprite);
                Debug.Log("Fire Extinguisher nearby: " + targetObject.name);
                return;
            }
            else if (hasExtinguisher && hit.CompareTag("Fire"))
            {
                targetObject = hit.gameObject;
                ShowButton(useSprite);
                Debug.Log("Fire nearby: " + targetObject.name);
                return;
            }
        }

        HideButton();
    }

    void ShowButton(Sprite sprite)
    {
        if (!actionButton.gameObject.activeSelf)
            Debug.Log("Showing UI button.");

        actionButton.gameObject.SetActive(true);
        buttonImage.sprite = sprite;
        Debug.Log("Button sprite set to: " + sprite.name);
    }

    void HideButton()
    {
        if (actionButton.gameObject.activeSelf)
            Debug.Log("Hiding UI button.");

        actionButton.gameObject.SetActive(false);
    }

    void OnButtonPressed()
    {
        if (targetObject == null)
        {
            Debug.Log("Button pressed but no target object.");
            return;
        }

        if (!hasExtinguisher && targetObject.CompareTag("FireExtinguisher"))
        {
            PickUpExtinguisher(targetObject);
        }
        else if (hasExtinguisher && targetObject.CompareTag("Fire"))
        {
            ExtinguishFire(targetObject);
        }

        HideButton();
    }

    void PickUpExtinguisher(GameObject extinguisher)
    {
        hasExtinguisher = true;
        extinguisher.SetActive(false);
        Debug.Log("Picked up Fire Extinguisher: " + extinguisher.name);
    }

    void ExtinguishFire(GameObject fire)
    {
        hasExtinguisher = false;
        Debug.Log("Fire extinguished: " + fire.name);
        smoke.SetActive(true);
        fire.SetActive(false);
        onFireExtinguished?.Invoke(fire);
        UnlockNextLevel();
    }

    void SpawnParticleEffect(GameObject fire)
    {
        if (smoke != null)
        {
            smoke.gameObject.SetActive(true);
            StartCoroutine(HideAfterDelay(smoke.gameObject, 2.5f));
            Debug.Log("Smoke shown for fire: " + fire.name);
        }
    }

    IEnumerator HideAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }

    void UnlockNextLevel()
    {
        // Mark current level as completed
        PlayerPrefs.SetInt(currentLevelKey + "_completed", 1);

        // Unlock next level
        PlayerPrefs.SetInt(nextLevelKey + "_unlocked", 1);

        PlayerPrefs.Save();
        Debug.Log($"{currentLevelKey} completed! {nextLevelKey} unlocked!");
    }
}
