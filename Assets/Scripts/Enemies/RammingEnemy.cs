using UnityEngine;

public class RammingEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 8f;
    public float ramDamage = 25f;
    public Transform player;

    void Update()
    {
        if (player == null) return;

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //move toward player
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
    }

    //hit player
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("ramming enemy hit player");
        }
    }
}