using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BichoSpawn : MonoBehaviour
{
    // Start is called before the first frame update
    private Camera camera;

    public GameObject BichoVerde;

    float initialTimeSpawn = 5f;

    GameManager gameManager;




    void Start()
    {

        

        float y = Random.Range(-5, 6);

        Vector3 randomSpawnPosition = new Vector3(-8, y, 0); //genera una localización random para el objeto

        GameObject bicho = Instantiate(BichoVerde, randomSpawnPosition, Quaternion.identity);

        

    }
       




        // Update is called once per frame
        void Update()
        {

        

    }

       
    
}


   
