using UnityEngine;

public class NormalEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 3f;
    public float stopDistance = 6f;
    public float fireRate = 1.5f;

    //shooting
    public GameObject enemyBulletPrefab;
    public Transform firePoint;
    public Transform player;

    private float nextFireTime;

    void Update()
    {
        if (player == null) return;

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //move toward player
        if (Vector2.Distance(transform.position, player.position) > stopDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }

        //shoot
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    //fire bullet
    void Shoot()
    {
        if (enemyBulletPrefab == null || firePoint == null) return;

        Instantiate(enemyBulletPrefab, firePoint.position, firePoint.rotation);
    }
}