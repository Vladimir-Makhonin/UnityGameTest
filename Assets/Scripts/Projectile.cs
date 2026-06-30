using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    public Sprite[] sprites;
    public float[] speeds;
    public int[] damages;
    public RuntimeAnimatorController[] animators;

    public int typeOfProjectile;

    private Sprite sprite;
    private float speed;
    private float speed2;
    public int damage;
    private Animator _animator;

    
    private SpriteRenderer _spriteRenderer;

    


    private Vector3 direction = Vector3.zero;

    private bool hasDirectionHalfway = false, hasTargetSet = false;

    private Camera camera;

    private GameObject meteor;

    private delegate void MoveProjectile();
    private MoveProjectile Launch;


    GameManager gameManager;

    void Start()
    {

        sprite = sprites[typeOfProjectile];
        speed = speeds[typeOfProjectile] ;
        damage = damages[typeOfProjectile];

        

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = sprite;

        _animator = gameObject.AddComponent<Animator>();
        _animator.runtimeAnimatorController = animators[typeOfProjectile];

        Destroy(gameObject, 15f);

        camera = Camera.main;

        meteor = GameObject.Find("Meteor");
        // meteor = GameObject.FindGameObjectWithTag("Player");

        if (typeOfProjectile == 0 || typeOfProjectile == 1)
        {
            Launch = MoveWeaponOrNuke;
        }
        else
        {
            Launch = MoveSatellite;
        }


        gameManager = GameObject.Find("AI").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        

        /* if (typeOfProjectile == 0 || typeOfProjectile == 1)
         {
             MoveWeaponOrNuke();
         }
         else
         {
             MoveSatellite();
         }
        */

        Launch();

        if (gameManager.endGame)
        {
            Destroy(gameObject);
        }
    }


    void MoveWeaponOrNuke()
    {
        transform.position = transform.position + speed * Time.deltaTime * Vector3.left;

    }

    void MoveSatellite()
    {

        if (!hasDirectionHalfway)
        {
            float x = 0f;
            float y = Random.Range(-camera.orthographicSize, camera.orthographicSize);
            float z = transform.position.z;
            Vector3 halfPoint = new Vector3(x, y, z);
            direction = halfPoint - transform.position;
            direction = direction.normalized;
            hasDirectionHalfway = true;
        }

        if (transform.position.x <= 0f && !hasTargetSet)
        {
            direction = meteor.transform.position - transform.position;
            direction = direction.normalized;
            hasTargetSet = true;
        }
        
        transform.position = transform.position + speed * Time.deltaTime * direction;
    }
}
