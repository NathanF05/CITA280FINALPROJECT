using System;
using System.Collections;
using UnityEngine;

public class cuttingFoodScript : MonoBehaviour
{
    public GameObject knifeObject;
    private Rigidbody2D rb;
    public GameHandler gameHandler;
    public FoodChanger foodChanger;
    public Sprite knife;
    public SpriteRenderer knifeDisplay;
    public Boolean timerChecker = false;
    public AudioSource soundPlayer;
    public bool gameStarted = false;
    public bool vegetableCounted = false;

    void Start()
    {
        knifeDisplay.sprite = knife;
        knifeDisplay.transform.localScale = new Vector3(0.17f, 0.25f, 0.1f);
        knifeDisplay.transform.localPosition = new Vector3(-5.91f, -5.05f);
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (!gameStarted) return;

        // Handle jumping
        if (Input.GetButtonDown("Jump") && timerChecker == false && foodChanger.getGameFinished() == false)
        {
            gameHandler.addCuttingScore();
            rb.position = rb.position + Vector2.right * 2;
            soundPlayer.PlayOneShot(soundPlayer.clip);
        }
        if(gameHandler.returnCuttingScore() == 6 && !vegetableCounted)
        {
            vegetableCounted = true;
            gameHandler.addVegetableScore();
            StartCoroutine(kinfeRemoveTimer());
        }
        deleteKnife();
    }
    private void deleteKnife()
    {
        if (foodChanger.getGameFinished() == true)
        {
            Destroy(knifeObject);
        }
    }
    IEnumerator kinfeRemoveTimer()
    {
        timerChecker = true;

        //knifeDisplay.sprite = null;

        yield return new WaitForSeconds(2f);

        knifeDisplay.transform.localPosition = new Vector3(-5.91f, -5.05f);

        timerChecker = false;

    }
}
