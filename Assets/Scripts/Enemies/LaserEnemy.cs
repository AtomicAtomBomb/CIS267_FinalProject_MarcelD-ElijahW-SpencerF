using UnityEngine;

public class LaserEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 2f;
    public float stopDistance = 8f;
    public Transform player;

    //laser settings
    public float laserRange = 15f;
    public float laserDamage = 10f;
    public float fireRate = 2f;
    public Transform firePoint;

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

        //fire laser
        if (Time.time >= nextFireTime)
        {
            FireLaser();
            nextFireTime = Time.time + fireRate;
        }
    }

    //laser attack
    void FireLaser()
    {
        if (firePoint == null) return;

        RaycastHit2D hit = Physics2D.Raycast(firePoint.position, firePoint.up, laserRange);

        if (hit.collider != null)
        {
            Debug.Log("laser hit " + hit.collider.gameObject.name);
        }
    }
}