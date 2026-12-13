using UnityEngine;

public class RifleEnemy : MonoBehaviour
{
    //movement settings
    public float moveSpeed = 3f;
    public float attackRange = 20f;

    //shooting settings
    public GameObject bulletPrefab;
    public float fireRate = 1.5f;
    public float bulletOffset = 1f;

    private Transform player;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("player_ship");
        audioSource = gameObject.GetComponent<AudioSource>();

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //move toward player
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }

        //shoot at player
        if (distance <= attackRange && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    //fire bullet
    void Shoot()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        Vector3 spawnPosition = fireAnimationPoint.position; //transform.position + (Vector3)(direction * bulletOffset);

        //rotate bullet toward player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.Euler(0f, 0f, angle));

        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();

        if (enemyBullet != null)
        {
            enemyBullet.SetDirection(direction);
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
