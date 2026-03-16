using UnityEngine;
using TMPro; 

public class TimerManager : MonoBehaviour
{
    [Header("Riferimenti UI")]
    public TextMeshProUGUI timerText;

    private float currentTime = 0f;
    private bool isRunning = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            isRunning = !isRunning;
        }

        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}