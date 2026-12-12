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
    public BoxCollider2D bc;
    public float damage = 25f;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();

        //check power boost
        GameObject player = GameObject.FindWithTag("player_ship");

        if (player != null)
        {
            PlayerPowerUps powerUps = player.GetComponentInParent<PlayerPowerUps>();

            if (powerUps != null)
            {
                damage *= powerUps.damageMultiplier;
            }
        }

        Destroy(gameObject, timeToLiveBullets);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            audioSource.PlayOneShot(enemyHit);
            rb.bodyType = RigidbodyType2D.Static;
            sr.color = Color.yellow;
            bc.enabled = false;

            //damage enemy
            EnemyHealth enemyHealth = collision.gameObject.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }

}
