using UnityEngine;

public class MothershipEnemy : MonoBehaviour
{
    //enemy settings
    public Transform player;

    //spawning
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public float spawnRate = 5f;

    //shooting
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float bulletForce = 15f;

    private float nextSpawnTime;
    private float nextFireTime;

    void Update()
    {
        if (player == null) return;

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //spawn enemies
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
        }

        //shoot
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    //create enemy
    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoint == null) return;

        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    //fire bullet
    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
        }
    }
}