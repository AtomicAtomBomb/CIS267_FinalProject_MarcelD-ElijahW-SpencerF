using UnityEngine;

public class MothershipEnemy : MonoBehaviour
{
    //enemy settings
    public Transform player;

    //spawning
    [SerializeField] private GameObject rifle_enemy;
    [SerializeField] private GameObject minigun_enemy;
    [SerializeField] private GameObject bombing_enemy;
    [SerializeField] private GameObject ramming_enemy;
    [SerializeField] private GameObject mothership_enemy;
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public float spawnRate = 5f;

    //shooting
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float bulletForce = 15f;

    private float nextSpawnTime;
    private float nextFireTime;
    //audio
    public AudioSource audioSource;
    public AudioClip rifleSound;
    //public AudioClip minigunSound;
    //public AudioClip shotgunSound;
    public AudioClip hitSound;
    //animation
    public Transform fireAnimationPoint;
    [SerializeField] private GameObject fireEffectPrefab;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("player_ship");
        //audioSource = gameObject.GetComponent<AudioSource>();

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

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
        //if (enemyPrefab == null || spawnPoint1 == null) return;
        int e = Random.Range(1, 5);
        GameObject enemy;
        if (e == 1)
        {
            enemy = rifle_enemy;
            int s = Random.Range(1, 3);
            if (s == 1)
            {
                Instantiate(enemy, spawnPoint1.position, Quaternion.identity);
            }
            else
            {
                Instantiate(enemy, spawnPoint2.position, Quaternion.identity);
            }
        }
        else if (e == 2)
        {
            enemy = minigun_enemy;
            int s = Random.Range(1, 3);
            if (s == 1)
            {
                Instantiate(enemy, spawnPoint1.position, Quaternion.identity);
            }
            else
            {
                Instantiate(enemy, spawnPoint2.position, Quaternion.identity);
            }
        }
        else if (e == 3)
        {
            enemy = bombing_enemy;
            int s = Random.Range(1, 3);
            if (s == 1)
            {
                Instantiate(enemy, spawnPoint1.position, Quaternion.identity);
            }
            else
            {
                Instantiate(enemy, spawnPoint2.position, Quaternion.identity);
            }
        }
        else if (e == 4)
        {
            enemy = ramming_enemy;
            int s = Random.Range(1, 3);
            if (s == 1)
            {
                Instantiate(enemy, spawnPoint1.position, Quaternion.identity);
            }
            else
            {
                Instantiate(enemy, spawnPoint2.position, Quaternion.identity);
            }
        }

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
        playFireEffect(0.2f);
        audioSource.PlayOneShot(rifleSound);
    }
    private void playFireEffect(float scale) {
        GameObject fireEffect = Instantiate(fireEffectPrefab, fireAnimationPoint.position, fireAnimationPoint.rotation);
        fireEffect.transform.localScale = new Vector3(scale, scale, 1f);
        fireEffect.GetComponent<Animator>().Play("bullet_fire_effect");
        Destroy(fireEffect, 0.25f);
    }
}
