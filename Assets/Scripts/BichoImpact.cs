using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BichoImpact : MonoBehaviour
{

    [Header("Lives")]
    public int lives = 2;

    private GameManager gameManager;

    

    


    void Start()
    {
        gameManager = GameObject.Find("AI").GetComponent<GameManager>();

       


    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Debug.Log("BOOM!");



        lives = lives - 1;
        


        Debug.Log("Lives Bicho: " + lives);
        


        if (lives <= 0)
        {

            Destroy(gameObject);

            Debug.Log("Bicho destroyed!");

        }
        


            

        }
        
    
}
