using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    //health
    public float maxHealth = 100f;
    public float currentHealth;
    //explosion
    public GameObject explosionPrefab;
    //game over
    public GameOverMenu gameOverMenu;

    private PlayerPowerUps powerUps;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        powerUps = GetComponent<PlayerPowerUps>();
    }

    //take damage
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        //check shield
        if (powerUps != null && powerUps.shieldActive)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    //heal player
    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    //player death
    void Die()
    {
        if (isDead) return;

        isDead = true;

        //spawn explosion
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        Debug.Log("player died");

        //show game over
        if (gameOverMenu != null)
        {
            gameOverMenu.ShowGameOver();
        }

        //remove player
        Destroy(gameObject);
    }
}