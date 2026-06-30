using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveMeteor : MonoBehaviour
{

    [Header("Velocidad Meteoro")]
    public float speed = 10f;

    private float lastMousePositionY;

    GameManager gameManager;


    void Start()
    {

        lastMousePositionY = Input.mousePosition.y;

        gameManager = GameObject.Find("AI").GetComponent<GameManager>();


    }

    // Update is called once per frame
    void Update()
    {


        if (!gameManager.endGame)
       {

        
        if ((Input.GetKey(KeyCode.UpArrow) || Input.mousePosition.y > lastMousePositionY) && transform.position.y < 5f)
        {
            transform.position = transform.position + speed * Time.deltaTime * Vector3.up;
        }

        if ((Input.GetKey(KeyCode.DownArrow) || Input.mousePosition.y < lastMousePositionY) && transform.position.y > -5f)
        {
            transform.position = transform.position + speed * Time.deltaTime * Vector3.down;
        }

        lastMousePositionY = Input.mousePosition.y;


       }

    }
}
