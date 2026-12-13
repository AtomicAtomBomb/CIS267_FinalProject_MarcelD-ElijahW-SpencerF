using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using UnityEngine;
using UnityEngine.Audio;


public class BulletScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip enemyHit;
    public float timeToLiveBullets = 2f;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Collider2D coll;
    public float damage = 25f;
    [SerializeField] private Animator animator;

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            rb.bodyType = RigidbodyType2D.Static;
            sr.color = Color.yellow;
            coll.enabled = false;
            audioSource.PlayOneShot(enemyHit);
            animator.Play("bullet_fire_effect");
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            Debug.Log("Bullet Gone");

            //damage enemy
            EnemyHealth enemyHealth = collision.gameObject.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(this.gameObject, 0.25f);
        }
    }

}
