using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AISpawnPlanet : MonoBehaviour
{
    [Header ("Prefab Planeta")]
    public GameObject prefabPlanet;

    private int typePlanet;

    public float MinTimeSpawnPlanet, MaxTimeSpawnPlanet;


    private float TimeSpawnPlanet;
    private float timePlanet;

    void Start()
    {


        

    }

  
    void Update()
    {

        timePlanet = timePlanet + Time.deltaTime;

        if (timePlanet > TimeSpawnPlanet)
        {
            typePlanet = Random.Range(0, 4);
            float y = Random.Range(-5, 6);

            Vector3 randomSpawnPosition = new Vector3(transform.position.x, y, 15f); //genera una localización random para el objeto

            GameObject planet = Instantiate(prefabPlanet, randomSpawnPosition, Quaternion.identity);

            planet.GetComponent<MovePlanet>().typePlanet = typePlanet;

            timePlanet = 0f;
            
            TimeSpawnPlanet = Random.Range(MinTimeSpawnPlanet, MaxTimeSpawnPlanet);

        }

       
    }
}
