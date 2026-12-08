using UnityEngine;

public class BombEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 7f;
    public Transform player;

    //bomb settings
    public GameObject bombPrefab;
    public float bombRate = 2f;

    private float nextBombTime;

    void Update()
    {
        if (player == null) return;

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //move toward player
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        //drop bomb
        if (Time.time >= nextBombTime)
        {
            DropBomb();
            nextBombTime = Time.time + bombRate;
        }
    }

    //create bomb
    void DropBomb()
    {
        if (bombPrefab == null) return;

        Instantiate(bombPrefab, transform.position, Quaternion.identity);
    }
}