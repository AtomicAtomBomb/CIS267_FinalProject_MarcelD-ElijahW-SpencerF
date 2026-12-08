using UnityEngine;

public class PowerPickup : MonoBehaviour
{
    //power settings
    public float damageMultiplier = 2f;
    public float duration = 10f;

    //pickup power
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUps powerUps = other.GetComponent<PlayerPowerUps>();

            if (powerUps != null)
            {
                powerUps.AddPowerBoost(damageMultiplier, duration);
                Destroy(gameObject);
            }
        }
    }
}