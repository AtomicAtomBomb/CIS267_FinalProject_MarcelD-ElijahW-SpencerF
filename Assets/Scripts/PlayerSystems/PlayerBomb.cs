using UnityEngine;
using System.Collections.Generic;

public class PlayerBomb : MonoBehaviour
{
    //bomb settings
    public float damage = 50f;
    public float explosionRadius = 3f;
    public float lifetime = 3f;

    //explosion
    public GameObject explosionPrefab;

    private bool exploded = false;

    void Start()
    {
        //explode after time
        Invoke(nameof(Explode), lifetime);
    }

    //hit enemy
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<EnemyHealth>() != null)
        {
            Explode();
        }
    }

    //hit enemy
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponentInParent<EnemyHealth>() != null)
        {
            Explode();
        }
    }

    //explode bomb
    void Explode()
    {
        if (exploded) return;

        exploded = true;

        //damage nearby enemies
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy != null && damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }

        //create explosion
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        //remove bomb
        Destroy(gameObject);
    }

    //show explosion radius
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}