using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    //health
    public float maxHealth = 100f;
    public float currentHealth;

    private PlayerPowerUps powerUps;

    void Start()
    {
        currentHealth = maxHealth;
        powerUps = GetComponent<PlayerPowerUps>();
    }

    //take damage
    public void TakeDamage(float damage)
    {
        //check shield
        if (powerUps != null && powerUps.shieldActive)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //heal player
    public void Heal(float amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    //player death
    void Die()
    {
        Debug.Log("player died");
    }
}