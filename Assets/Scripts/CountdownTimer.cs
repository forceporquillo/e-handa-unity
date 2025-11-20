using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountdownAndEnableUI : MonoBehaviour
{
    public int countdownTime = 3;       // countdown in seconds
    public GameObject panelRoot;        // root panel of your UI (to hide)
    public GameObject joystick;         // your custom joystick

    private bool inputEnabled = false;

    void Start()
    {
        // Disable joystick at start
        if (joystick != null) joystick.SetActive(false);

        // Start the countdown
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        int currentTime = countdownTime;

        while (currentTime > 0)
        {
            Debug.Log(currentTime); // optional: show countdown in console
            yield return new WaitForSeconds(1f);
            currentTime--;
        }

        Debug.Log("GO!");

        // Enable joystick input
        if (joystick != null) joystick.SetActive(true);

        // Hide the panel
        if (panelRoot != null) panelRoot.SetActive(false);

        inputEnabled = true;
    }

    void Update()
    {
        if (inputEnabled)
        {
            // You can check keyboard input here if needed
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("Space key pressed!");
            }
        }
    }
}
