using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    //heal amount
    public float healAmount = 25f;

    //pickup health
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.Heal(healAmount);
                Destroy(gameObject);
            }
        }
    }
}