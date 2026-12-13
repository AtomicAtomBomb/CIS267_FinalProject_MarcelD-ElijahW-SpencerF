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
    //animation
    public Transform fireAnimationPoint;
    [SerializeField] private GameObject fireEffectPrefab;
    //audio
    public AudioSource audioSource;
    public AudioClip rifleSound;
    //public AudioClip minigunSound;
    //public AudioClip shotgunSound;
    public AudioClip hitSound;

    void Start()
    {
        //increase damage based on round
        EnemyDifficulty difficulty = FindAnyObjectByType<EnemyDifficulty>();

        if (difficulty != null)
        {
            ramDamage *= difficulty.GetDamageMultiplier();
        }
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
            playFireEffect(0.35f);
            audioSource.PlayOneShot(hitSound);
            playerHit = true;
        }
    }
    private void playFireEffect(float scale) {
        GameObject fireEffect = Instantiate(fireEffectPrefab, fireAnimationPoint.position, fireAnimationPoint.rotation);
        fireEffect.transform.localScale = new Vector3(scale, scale, 1f);
        fireEffect.GetComponent<Animator>().Play("bullet_fire_effect");
        Destroy(fireEffect, 0.25f);
    }
}
