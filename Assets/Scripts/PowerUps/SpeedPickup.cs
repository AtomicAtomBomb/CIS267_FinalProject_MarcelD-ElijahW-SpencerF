using UnityEngine;

public class SpeedPickup : MonoBehaviour
{
    //speed settings
    public float speedMultiplier = 1.5f;
    public float duration = 10f;

    //pickup speed
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUps powerUps = other.GetComponent<PlayerPowerUps>();

            if (powerUps != null)
            {
                powerUps.AddSpeedBoost(speedMultiplier, duration);
                Destroy(gameObject);
            }
        }
    }
}