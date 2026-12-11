using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    //heal amount
    public float healAmount = 25f;

    //pickup health
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player_ship"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

            if (health != null)
            {
                health.Heal(healAmount);
                Destroy(gameObject);
            }
        }
    }
}