
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 999f;

    [Header("References")]
    public TMP_Text timerText;
    public Slider stirringSlider;

    private float timeRemaining;
    private bool timerRunning = true;

    void Start()
    {
        timeRemaining = startingTime;
        UpdateTimerText();
    }

    void Update()
    {
        if (!timerRunning)
            return;

        // Count down every second
        timeRemaining -= Time.deltaTime;

        // Check if player completed stirring
        if (stirringSlider.value >= stirringSlider.maxValue)
        {
            timerRunning = false;
            Debug.Log("You Win!");
            return;
        }

        // Check if time ran out
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerRunning = false;

            Debug.Log("Time's Up! You Lose!");
        }

        UpdateTimerText();
    }

    void UpdateTimerText()
    {
        timerText.text = "Time: " +
            Mathf.CeilToInt(timeRemaining).ToString();
    }
}
