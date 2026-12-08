using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    //health
    public float maxHealth = 100f;
    public float currentHealth;

    //set starting health
    void Start()
    {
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
        Destroy(gameObject);
    }
}