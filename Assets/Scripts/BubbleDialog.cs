using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NPCDialogUI : MonoBehaviour
{
    public Image avatarImage;
    public TMP_Text dialogText;

    public void Show(string message, Sprite avatar)
    {
        avatarImage.sprite = avatar;
        dialogText.text = message;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}