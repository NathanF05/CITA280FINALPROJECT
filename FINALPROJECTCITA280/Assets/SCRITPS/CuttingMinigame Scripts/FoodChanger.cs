using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using UnityEngine.SceneManagement;

public class FoodChanger : MonoBehaviour
{
    public GameObject foodObject;
    public GameHandler gameHandler;
    public cuttingFoodScript cuttingFood;
    public Sprite[] foodSprites;
    public Sprite[] choppedFoodSprites;
    public SpriteRenderer foodDisplay;
    public Boolean timerChecker = false;
    public Boolean gameFinished = false;
    int i = 0;
    public CuttingMiniGameDialog gameDialog;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foodDisplay.sprite = foodSprites[i];
        foodDisplay.transform.localScale = new Vector3(1.389486f, 1.400661f, 1.5f);
        foodDisplay.transform.localPosition = new Vector3(-0.81f, -0.17f);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameFinished) return;

        if (gameHandler.getTime() <= -1)
        {
            gameFinished = true;
            gameDialog.PlayFailure(() =>
            {
                SceneManager.LoadScene("BoilingMinigameScene");
            });
        }
        else if (gameHandler.returnVegetableScore() == 8)
        {
            gameFinished = true;
            foodDisplay.sprite = choppedFoodSprites[i];
            gameDialog.PlaySuccess(() =>
            {
                SceneManager.LoadScene("BoilingMinigameScene");
            });
        }

        if (!gameFinished)
        {
            changeFood();
        }
    }

    void changeFood()
    {
        if (gameHandler.returnCuttingScore() == 6 && timerChecker == false && getGameFinished() == false)
        {
            timerChecker = true;
            StartCoroutine(choppedFoodTimer());
            gameHandler.setCuttingScore(0);
        }

        if (getGameFinished() == true)
        {
            //endText.enabled = true;
            //StartCoroutine(gameHandler.moveToNextSceneTimer());
        }
    }

    public Boolean getGameFinished()
    {
        return gameFinished;
    }

    IEnumerator choppedFoodTimer()
    {
        if (i < foodSprites.Length)
        {
            foodDisplay.sprite = choppedFoodSprites[i];

            yield return new WaitForSeconds(2f);

            i++;

            Debug.Log(i);

            if (i < foodSprites.Length)
            {
                foodDisplay.sprite = foodSprites[i];
                timerChecker = false;
                cuttingFood.vegetableCounted = false;
            } else
            {
                gameFinished = true;
            }

        }

    }
}
