using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    //bullet settings
    public float damage = 10f;
    public float speed = 8f;
    public float lifetime = 3f;

    //sound
    public AudioSource audioSource;
    public AudioClip bulletHit;

    private Vector2 direction;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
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
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    //damage player
    void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth playerHealth = collision.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            //play hit sound
            if (audioSource != null && bulletHit != null)
            {
                audioSource.PlayOneShot(bulletHit);
            }

            Destroy(gameObject, 0.2f);
        }
    }
}