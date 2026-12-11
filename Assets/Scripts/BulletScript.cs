using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public class BulletScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip enemyHit;
    public float timeToLiveBullets = 2f;
    public Rigidbody2D rb;
    public SpriteRenderer sr;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        Destroy(gameObject, timeToLiveBullets);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            audioSource.PlayOneShot(enemyHit);
            rb.bodyType = RigidbodyType2D.Static;
            sr.color = Color.yellow;
        }
    }

}
