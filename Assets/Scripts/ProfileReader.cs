using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ProfileReader : MonoBehaviour
{
    [Header("Text Fields (Read-Only)")]
    public TMP_Text usernameText;
    public TMP_Text ageText;
    public TMP_Text genderText;

    [Header("Canvas & Buttons")]
    public GameObject profileCanvas; // The canvas to display
    public Button showButton;        // Button to show the canvas
    public Button hideButton;        // Button to hide the canvas

    private PlayerProfile currentProfile;

    void Start()
    {
        LoadProfile();

        if (showButton != null)
            showButton.onClick.AddListener(ShowProfile);

        if (hideButton != null)
            hideButton.onClick.AddListener(HideProfile);

        // Start hidden
        if (profileCanvas != null)
            profileCanvas.SetActive(false);
    }

    void LoadProfile()
    {
        if (PlayerPrefs.HasKey("PlayerProfile"))
        {
            string json = PlayerPrefs.GetString("PlayerProfile");
            currentProfile = JsonUtility.FromJson<PlayerProfile>(json);

            usernameText.text = "Username: " + (!string.IsNullOrEmpty(currentProfile.username) ? currentProfile.username : "N/A");
            ageText.text = "Age: " + (currentProfile.age > 0 ? currentProfile.age.ToString() : "N/A");
            genderText.text = "Gender: " + (!string.IsNullOrEmpty(currentProfile.gender) ? currentProfile.gender : "N/A");
        }
        else
        {
            usernameText.text = "Username: N/A";
            ageText.text = "Age: N/A";
            genderText.text = "Gender: N/A";

            currentProfile = new PlayerProfile("", 0, "");
        }

        // Show the canvas
        if (profileCanvas != null) profileCanvas.SetActive(true);
    }

    void HideProfile()
    {
        if (profileCanvas != null)
            profileCanvas.SetActive(false);
    }

    void ShowProfile()
    {
        if (profileCanvas != null)
            profileCanvas.SetActive(true);
    }
}
