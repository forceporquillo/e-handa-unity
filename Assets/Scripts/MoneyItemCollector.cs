using UnityEngine;
using UnityEngine.UI;
using System;

public class ItemCollector : MonoBehaviour
{
    [Header("Player Settings")]
    public Transform player;
    public float interactRange = 2f;

    [Header("UI Button")]
    public Button actionButton;
    public Sprite pickSprite;

    [Header("Level Keys")]
    public string currentLevelKey;
    public string nextLevelKey;

    private Image buttonImage;

    private GameObject targetObject;

    private bool hasMoney = false;
    private bool hasDocuments = false;

    public Action OnAllItemsCollected;

    void Start()
    {
        if (actionButton == null)
        {
            Debug.LogError("[ItemCollector] ERROR: actionButton not assigned!");
            return;
        }

        buttonImage = actionButton.GetComponent<Image>();
        actionButton.gameObject.SetActive(false);

        actionButton.onClick.AddListener(OnButtonPressed);

        Debug.Log("[ItemCollector] Initialized successfully. Waiting for interactions...");
    }

    void Update()
    {
        CheckForInteraction();
    }

    void CheckForInteraction()
    {
        targetObject = null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, interactRange);
        Debug.Log("[ItemCollector] Checking for interactable items... Hits found: " + hits.Length);

        foreach (var hit in hits)
        {
            // MONEY LOGIC
            if (!hasMoney && hit.CompareTag("Money"))
            {
                targetObject = hit.gameObject;
                Debug.Log("[ItemCollector] Money detected nearby: " + targetObject.name);
                ShowButton(pickSprite);
                return;
            }

            // DOCUMENTS LOGIC
            if (!hasDocuments && hit.CompareTag("Documents"))
            {
                targetObject = hit.gameObject;
                Debug.Log("[ItemCollector] Documents detected nearby: " + targetObject.name);
                ShowButton(pickSprite);
                return;
            }
        }

        HideButton();
    }

    void ShowButton(Sprite sprite)
    {
        if (!actionButton.gameObject.activeSelf)
            Debug.Log("[ItemCollector] Showing action button.");

        actionButton.gameObject.SetActive(true);
        buttonImage.sprite = sprite;

        Debug.Log("[ItemCollector] Button sprite set to: " + sprite.name);
    }

    void HideButton()
    {
        if (actionButton.gameObject.activeSelf)
            Debug.Log("[ItemCollector] Hiding action button.");

        actionButton.gameObject.SetActive(false);
    }

    void OnButtonPressed()
    {
        if (targetObject == null)
        {
            Debug.Log("[ItemCollector] Button pressed but targetObject is NULL.");
            return;
        }

        Debug.Log("[ItemCollector] Button pressed. Target detected: " + targetObject.name);

        if (!hasMoney && targetObject.CompareTag("Money"))
        {
            PickMoney(targetObject);
        }
        else if (!hasDocuments && targetObject.CompareTag("Documents"))
        {
            PickDocuments(targetObject);
        }

        HideButton();
    }

    void PickMoney(GameObject money)
    {
        hasMoney = true;
        money.SetActive(false);

        Debug.Log("[ItemCollector] Money collected! Object: " + money.name);
        CheckCompletion();
    }

    void PickDocuments(GameObject documents)
    {
        hasDocuments = true;
        documents.SetActive(false);

        Debug.Log("[ItemCollector] Documents collected! Object: " + documents.name);
        CheckCompletion();
    }

    void CheckCompletion()
    {
        Debug.Log("[ItemCollector] Checking completion... HasMoney: " + hasMoney + " | HasDocuments: " + hasDocuments);

        if (hasMoney && hasDocuments)
        {
            Debug.Log("[ItemCollector] 🎉 ALL REQUIRED ITEMS COLLECTED!");

            OnAllItemsCollected?.Invoke();
            UnlockNextLevel();
        }
    }

    void UnlockNextLevel()
    {
        Debug.Log($"[ItemCollector] Saving completion... Level '{currentLevelKey}' completed. Unlocking '{nextLevelKey}'");

        PlayerPrefs.SetInt(currentLevelKey + "_completed", 1);
        PlayerPrefs.SetInt(nextLevelKey + "_unlocked", 1);
        PlayerPrefs.Save();

        Debug.Log("[ItemCollector] Progress saved successfully!");
    }
}
