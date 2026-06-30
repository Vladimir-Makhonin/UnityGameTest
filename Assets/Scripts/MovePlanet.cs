using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlanet : MonoBehaviour
{

    
    public Sprite[] sprites;

    [Header("Sprite planets")]
    public int typePlanet;

    private SpriteRenderer _spriteRenderer;

    [Header("Speed planet")]
    public float speed;


    

    void Start()
    {

        // _transform = GetComponent<Transform>();
        
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _spriteRenderer.sprite = sprites[typePlanet];

        float vel = Random.Range((float)0.2, (float)1);

        speed = vel;

        Destroy(gameObject, 70f);



        //Debug.Log("Mi posición es" + transform.position);
    }

    
    void Update()
    {
        // _transform.position = _transform.position + speed * Vector3.left * Time.deltaTime;

        //transform.position = transform.position + speed * Time.deltaTime * Vector3.left;

        

        transform.Translate(speed * Time.deltaTime * Vector3.left);

        //Debug.Log("Esto se ejecuta más veces");
    }
}
