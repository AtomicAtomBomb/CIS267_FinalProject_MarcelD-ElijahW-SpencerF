using UnityEngine;

public class RammingEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 8f;
    public float ramDamage = 25f;
    public Transform player;
    public Transform moveAfterHit;
    private bool playerHit = false;
    private float moveTowardsPlayerAgain = 0f;
    public float retreatDuration = 1f;

    void Start()
    {
        if (player == null)
        {
            GameObject playerShip = GameObject.FindWithTag("Player");

            if (playerShip == null)
            {
                playerShip = GameObject.Find("player_ship");
            }

            if (playerShip != null)
            {
                player = playerShip.transform;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        if (playerHit)
        {
            transform.position = Vector2.MoveTowards(transform.position, moveAfterHit.position, moveSpeed * Time.deltaTime);

            moveTowardsPlayerAgain += Time.deltaTime;

            if (moveTowardsPlayerAgain >= retreatDuration)
            {
                playerHit = false;
                moveTowardsPlayerAgain = 0f;
            }
        }
        else
        {
            Vector2 direction = player.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }

    //hit player
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player_ship"))
        {
            Debug.Log("ramming enemy hit player");

            //damage player
            PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(ramDamage);
            }

            playerHit = true;
        }
    }
}