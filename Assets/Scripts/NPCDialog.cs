//using UnityEngine;
//using TMPro;
//using System.Collections;

//[RequireComponent(typeof(Collider2D))]
//public class NPCDialogTrigger : MonoBehaviour
//{
//    [Header("UI Elements")]
//    public GameObject dialogPanel;       // Panel for this NPC
//    public TMP_Text dialogText;          // Text inside the panel
//    [TextArea(3, 10)]
//    public string[] dialogs;             // Dialogue lines
//    public float typingSpeed = 0.05f;
//    public float panelHideDelay = 2f;    // Delay after last message

//    private bool hasShown = false;       // Trigger once
//    private CanvasGroup panelCanvasGroup;

//    void Start()
//    {
//        // Ensure the panel has a CanvasGroup
//        panelCanvasGroup = dialogPanel.GetComponent<CanvasGroup>();
//        if (panelCanvasGroup == null)
//            panelCanvasGroup = dialogPanel.AddComponent<CanvasGroup>();

//        // Hide panel initially
//        panelCanvasGroup.alpha = 0f;
//        panelCanvasGroup.interactable = false;
//        panelCanvasGroup.blocksRaycasts = false;

//        dialogText.text = "";
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (hasShown) return;
//        if (!collision.CompareTag("Player")) return;

//        hasShown = true;
//        StartCoroutine(ShowDialogSequence());
//    }

//    private IEnumerator ShowDialogSequence()
//    {
//        // Show panel
//        panelCanvasGroup.alpha = 1f;
//        panelCanvasGroup.interactable = true;
//        panelCanvasGroup.blocksRaycasts = true;

//        // Type each message line by line
//        foreach (string message in dialogs)
//            yield return StartCoroutine(ShowMessage(message));

//        // Wait a few seconds before hiding
//        yield return new WaitForSeconds(panelHideDelay);

//        panelCanvasGroup.alpha = 0f;
//        panelCanvasGroup.interactable = false;
//        panelCanvasGroup.blocksRaycasts = false;
//    }

//    private IEnumerator ShowMessage(string message)
//    {
//        dialogText.text = "";

//        foreach (char c in message)
//        {
//            dialogText.text += c;
//            yield return new WaitForSeconds(typingSpeed);
//        }
//    }
//}
