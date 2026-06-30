using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class MoveBicho : MonoBehaviour
{

    GameObject bichoVerde;
    GameObject projectile;
    public float speed;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.right);

        //bichoVerde.transform.position = Vector3.MoveTowards(bichoVerde.transform.position, projectile.transform.position);
    }
}


