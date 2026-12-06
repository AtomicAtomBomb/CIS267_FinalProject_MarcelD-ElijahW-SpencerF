using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BulletScript : MonoBehaviour
{
    public float timeToLiveBullets = 2f;

    void Start()
    {
        Destroy(gameObject, timeToLiveBullets); ;
    }

}
