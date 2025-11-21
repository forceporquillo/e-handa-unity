using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class ProfileDialog : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField usernameInput;
    public TMP_InputField ageInput;
    public TMP_InputField genderInput;

    [Header("Buttons")]
    public Button saveButton;
    public Button cancelButton;
    public TMP_Text saveButtonText;

    [Header("Canvas References")]
    public GameObject profileCanvas;      // The current canvas to hide
    public GameObject confirmationCanvas; // The canvas to show after save

    private PlayerProfile originalProfile;
    private PlayerProfile currentProfile;

    void Start()
    {
        LoadProfile();

        usernameInput.onValueChanged.AddListener(OnInputChanged);
        ageInput.onValueChanged.AddListener(OnInputChanged);
        genderInput.onValueChanged.AddListener(OnInputChanged);

        saveButton.onClick.AddListener(OnSave);
        cancelButton.onClick.AddListener(OnCancel);

        UpdateSaveButton();
    }

    void LoadProfile()
    {
        if (PlayerPrefs.HasKey("PlayerProfile"))
        {
            string json = PlayerPrefs.GetString("PlayerProfile");
            currentProfile = JsonUtility.FromJson<PlayerProfile>(json);

            usernameInput.text = currentProfile.username;
            ageInput.text = currentProfile.age > 0 ? currentProfile.age.ToString() : "";
            genderInput.text = currentProfile.gender;

            originalProfile = new PlayerProfile(currentProfile.username, currentProfile.age, currentProfile.gender);
        }
        else
        {
            currentProfile = new PlayerProfile("", 0, "");
            originalProfile = new PlayerProfile("", 0, "");
        }
    }

    void OnInputChanged(string _)
    {
        UpdateSaveButton();
    }

    void UpdateSaveButton()
    {
        bool hasChanges =
            !string.IsNullOrEmpty(usernameInput.text) && usernameInput.text != originalProfile.username ||
            !string.IsNullOrEmpty(ageInput.text) && ageInput.text != originalProfile.age.ToString() ||
            !string.IsNullOrEmpty(genderInput.text) && genderInput.text != originalProfile.gender;

        saveButton.interactable = hasChanges;

        Color c = saveButton.image.color;
        c.a = hasChanges ? 1f : 0.5f;
        saveButton.image.color = c;

        if (saveButtonText != null)
        {
            Color textColor = saveButtonText.color;
            textColor.a = hasChanges ? 1f : 0.5f;
            saveButtonText.color = textColor;
        }
    }

    void OnSave()
    {
        if (string.IsNullOrEmpty(usernameInput.text) &&
            string.IsNullOrEmpty(ageInput.text) &&
            string.IsNullOrEmpty(genderInput.text))
        {
            Debug.Log("Nothing to save – all fields are default/empty.");
            return;
        }

        currentProfile.username = usernameInput.text;
        currentProfile.age = int.TryParse(ageInput.text, out int ageVal) ? ageVal : 0;
        currentProfile.gender = genderInput.text;

        string json = JsonUtility.ToJson(currentProfile);
        PlayerPrefs.SetString("PlayerProfile", json);
        PlayerPrefs.Save();

        originalProfile = new PlayerProfile(currentProfile.username, currentProfile.age, currentProfile.gender);

        UpdateSaveButton();
        Debug.Log("Profile saved: " + json);

        // Hide current canvas
        if (profileCanvas != null) profileCanvas.SetActive(false);

        // Show confirmation canvas
        if (confirmationCanvas != null) confirmationCanvas.SetActive(true);
    }

    void OnCancel()
    {
        usernameInput.text = originalProfile.username;
        ageInput.text = originalProfile.age > 0 ? originalProfile.age.ToString() : "";
        genderInput.text = originalProfile.gender;

        UpdateSaveButton();
    }
}
