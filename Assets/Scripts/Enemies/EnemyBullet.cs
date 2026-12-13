//using System.Numerics;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    //bullet settings
    public float damage = 10f;
    public float speed = 8f;
    public float lifetime = 3f;

    //sound
    public AudioSource audioSource;
    public AudioClip sfx_bulletHit;

    private Vector2 direction;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Collider2D coll;
    //
    [SerializeField] private Animator animator;
    //
    private bool bulletHit = false;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        //increase damage based on round
        EnemyDifficulty difficulty = FindAnyObjectByType<EnemyDifficulty>();

        if (difficulty != null)
        {
            damage *= difficulty.GetDamageMultiplier();
        }

        Destroy(gameObject, lifetime);
    }

    //set bullet direction
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    //move bullet
    void Update()
    {
        if (bulletHit == false)
        {
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }
    }

    //damage player
    void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth playerHealth = collision.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            bulletHit = true;
            rb.bodyType = RigidbodyType2D.Static;
            sr.color = Color.yellow;
            coll.enabled = false;
            //audioSource.PlayOneShot(enemyHit);
            animator.Play("bullet_fire_effect");
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            Debug.Log("Enemy Bullet Gone");

            playerHealth.TakeDamage(damage);

            //play hit sound
            if (audioSource != null && sfx_bulletHit != null)
            {
                audioSource.PlayOneShot(sfx_bulletHit);
            }

            Destroy(gameObject, 0.25f);
        }
    }
}
