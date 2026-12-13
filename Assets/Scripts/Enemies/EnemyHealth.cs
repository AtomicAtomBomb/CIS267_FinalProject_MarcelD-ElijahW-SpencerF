using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    //health
    public float maxHealth = 100f;
    public float currentHealth;

    public GameObject explosionPrefab;
    public float explosionSize;

    //set starting health
    void Start()
    {
        EnemyDifficulty difficulty = FindAnyObjectByType<EnemyDifficulty>();

        //check difficulty system
        if (difficulty == null)
        {
            Debug.LogWarning("EnemyDifficulty not found!");
        }
        else
        {
            Debug.Log("EnemyDifficulty found! Round: " + difficulty.currentRound);
        }

        if (difficulty != null)
        {
            //increase mothership health faster
            if (GetComponent<MothershipEnemy>() != null)
            {
                maxHealth *= 1f + (difficulty.currentRound - 1) * 0.30f;
            }
            else
            {
                maxHealth *= difficulty.GetHealthMultiplier();
            }
        }

        currentHealth = maxHealth;
    }

    //take damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //destroy enemy
    void Die()
    {
        EnemyDrops drops = GetComponent<EnemyDrops>();

        if (drops != null)
        {
            drops.DropCollectible();
        }

        //update enemy population
        if (GetComponent<MothershipEnemy>() == null)
        {
            MothershipEnemy.EnemyDestroyed();
        }

        //notify round system when mothership dies
        if (GetComponent<MothershipEnemy>() != null)
        {
            Level level = FindAnyObjectByType<Level>();

            if (level != null)
            {
                level.EnemyDefeated();
            }
        }

        //spawn explosion
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.localScale = new Vector3(explosionSize, explosionSize, 1f);
        }

        Destroy(gameObject);
    }
}