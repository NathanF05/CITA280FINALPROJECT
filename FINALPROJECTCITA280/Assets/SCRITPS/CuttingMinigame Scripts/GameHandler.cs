using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameHandler : MonoBehaviour
{
    // public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text vegetableCutScoreText;
    private static int cuttingScore = 0;
    private static int timerScore = 0;
    public static int vegetableScore = 0;
    public bool gameStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerScore = 30;
        setCuttingScore(0);
        setVegetableScore(0);
        UpdateTimer();
        UpdateVegetableScore();
    }

    public void StartGameTimer()
    {
        UpdateTimer();
        StartCoroutine(countDownTimer());
    }

    private void setVegetableScore(int newVegetableScore)
    {
        vegetableScore = 0;
    }

    private void UpdateVegetableScore()
    {
        vegetableCutScoreText.text = "Ingredients Cut: " + vegetableScore + "/8";
    }

    //This updates the timer text
    public void UpdateTimer()
    {

        timerText.text = "Timer: " + timerScore;
    }

    //This starts the timer
    public void subtractTime()
    {
        countDownTimer();
    }

    //This get's the time
    public int getTime()
    {
        return timerScore;
    }

    //Adds to the cutting score
    public void addCuttingScore()
    {
        cuttingScore += 1;
        //UpdateScore();
    }

    public void addVegetableScore()
    {
        vegetableScore += 1;
        UpdateVegetableScore();

    }

    //This returns the cutting score
    public int returnCuttingScore()
    {
        return cuttingScore;
    }

    //This sets the cutting score
    public void setCuttingScore(int newScore)
    {
        cuttingScore = newScore;
        //UpdateScore();
    }

    public int returnVegetableScore()
    {
        return vegetableScore;
    }

    //Timer!!!
    public IEnumerator countDownTimer()
    {
        if (getTime() > 0 && returnVegetableScore() != 8)
        {
            timerScore -= 1;
            yield return new WaitForSeconds(1f);
            UpdateTimer();
            StartCoroutine(countDownTimer());

        }
        else
        {
            timerScore -= 1;
        }
    }
    public IEnumerator moveToNextSceneTimer()
    {
        Debug.Log("THIS RAN!!!");
        yield return new WaitForSeconds(1f);
        Debug.Log("AFTER THE TIMER!!!");
        SceneManager.LoadScene("NextMiniGameScene");
    }
}
