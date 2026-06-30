using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AiSpawnPrejectiles : MonoBehaviour
{

    private Camera camera;

    public GameObject prefabProjectile;

    float initialTimeSpawn = 5f, timeDelaySpawn = 2f, timeSpawn;

    GameManager gameManager;

  
    void Start()
    {

        camera = Camera.main;

        timeSpawn = initialTimeSpawn;

        gameManager = gameObject.GetComponent<GameManager>();

        StartCoroutine("SpawnProjectiles");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnProjectiles()
    {
        int typeProjectile;
        while (!gameManager.endGame)
        {
            yield return new WaitForSeconds(timeSpawn);
            
            timeSpawn = timeDelaySpawn / (Time.fixedTime/20); //disminuye el tiempo de creación

            float y = Random.Range(-camera.orthographicSize, camera.orthographicSize);

            Vector3 initialPosition = new Vector3(transform.position.x, y, 10f);

            GameObject projectileCreated = Instantiate(prefabProjectile, initialPosition, Quaternion.identity);

            int probability = Random.Range(1, 11);

            switch (probability)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                       typeProjectile = 0;
                       break;

                case 6:
                case 7:
                case 8:
                       typeProjectile = 1;
                    break;
               
                default:
                       typeProjectile = 2;
                    break;



            }

            projectileCreated.GetComponent<Projectile>().typeOfProjectile = typeProjectile;
        }
    }
}
