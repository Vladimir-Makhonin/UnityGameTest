using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeteorImpact : MonoBehaviour
{

    [Header("Lives")]
    public int lives = 10;

    private GameManager gameManager;

    private Animator animator;
    public AudioSource audio1;
    public AudioSource audio2;

    public Image[] Hearts;
    

    void Start()
    {
        gameManager = GameObject.Find("AI").GetComponent<GameManager>();

        animator = gameObject.GetComponent<Animator>();
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       // Debug.Log("BOOM!");

        

        lives -= other.gameObject.GetComponent<Projectile>().damage;
        gameManager.score -= other.gameObject.GetComponent<Projectile>().damage * 500;


        Debug.Log("Lives: " + lives);
        Destroy(other.gameObject);

        audio1.Play();

        if (lives >= 4 && lives <= 8)
        {
            Hearts[2].gameObject.SetActive(false);
        }
        if (lives < 4)
        {
            Hearts[1].gameObject.SetActive(false);
        }

        if (lives > 0)
        {

        
        animator.SetTrigger("Impact");

        } else
        {
            Hearts[0].gameObject.SetActive(false);
            audio2.Play();
            animator.SetTrigger("Death");
            //gameManager.endGame = true;
            //Destroy(gameObject);
        }
    }
}
