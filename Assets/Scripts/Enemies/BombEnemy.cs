using UnityEngine;

public class BombEnemy : MonoBehaviour
{
    //enemy settings
    public float moveSpeed = 7f;
    public Transform player;
    private float ramDamage = 1f;

    //bomb settings
    public GameObject bombPrefab;
    public float bombRate = 2f;

    private float nextBombTime;
    //audio
    public AudioSource audioSource;
    public AudioClip shotgunSound;
    public AudioClip hitSound;
    //animation
    public Transform fireAnimationPoint;
    [SerializeField] private GameObject fireEffectPrefab;
    void Start()
    {
        //increase damage based on round
        EnemyDifficulty difficulty = FindAnyObjectByType<EnemyDifficulty>();

        if (difficulty != null)
        {
            ramDamage *= difficulty.GetDamageMultiplier();
        }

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
        playFireEffect(0.3f);
        audioSource.PlayOneShot(shotgunSound);
    }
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
            //playerHit = true;
        }
    }
    private void playFireEffect(float scale)
    {
        GameObject fireEffect = Instantiate(fireEffectPrefab, fireAnimationPoint.position, fireAnimationPoint.rotation);
        fireEffect.transform.localScale = new Vector3(scale, scale, 1f);
        fireEffect.GetComponent<Animator>().Play("bullet_fire_effect");
        Destroy(fireEffect, 0.25f);
    }

}
