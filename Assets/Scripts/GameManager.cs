using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public bool endGame = false;
    public bool victory;

    public float timeGame = 130f;
    private float playingTime = 0f;

    public Image VictoryMessage, DeafeatMessage;

    public Button pauseButton, resetButton;

    public TextMeshProUGUI scoreText, maxScoreText;

    public int score = 0;

    private bool pause;

    

    void Start()
    {
        StartCoroutine("FinishGame");
    }

 
    void Update()
    {
        playingTime += Time.deltaTime;

        if (!endGame && playingTime > timeGame)
        {
            endGame = true;
            victory = true;


        }

        if (!endGame)
        {
            score += 1;
            scoreText.text = "Score: " + score.ToString();
        }

        if (playingTime > 110f)
        {
            Time.timeScale = 0f;
        }

        if (playingTime > 5f)
        {
            
        }

        
    }



    IEnumerator FinishGame()
    
    {
        yield return new WaitUntil(() => endGame == true);

        pauseButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(true);

        int rating = PlayerPrefs.GetInt("score");
     
        if (score > rating)
        {
            rating = score;
        }

        PlayerPrefs.SetInt("score", rating);
        maxScoreText.gameObject.SetActive(true);
        maxScoreText.text = "Max Score: " + rating.ToString();


        

        if (victory)
        {
            VictoryMessage.gameObject.SetActive(true);
        }
        else
        {
            DeafeatMessage.gameObject.SetActive(true);
        }

    } 
	
}
