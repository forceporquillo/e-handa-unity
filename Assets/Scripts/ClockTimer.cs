using UnityEngine;
using TMPro;

public class ClockTimer : MonoBehaviour
{
    public TMP_Text timerText;       
    private float timeInSeconds = 0f;
    private bool isRunning = false;

    void Update()
    {
        if (!isRunning) return;  // Only update if timer is running

        timeInSeconds += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    // ▶ Start the timer from 0
    public void StartTimer()
    {
        timeInSeconds = 0f;
        isRunning = true;
    }

    // ⏸ Pause the timer
    public void PauseTimer()
    {
        isRunning = false;
    }

    // ▶ Resume the timer
    public void ResumeTimer()
    {
        isRunning = true;
    }

    // 🔄 Reset the timer (stops and sets to 0)
    public void ResetTimer()
    {
        timeInSeconds = 0f;
        isRunning = false;
        UpdateTimerDisplay();
    }

    // Optional: update display immediately
    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public float GetTotalTime()
    {
        return timeInSeconds;
    }

    public bool IsRunning() { 
        return isRunning; 
    }
}
