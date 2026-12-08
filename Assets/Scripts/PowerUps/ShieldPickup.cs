using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    //shield settings
    public float duration = 10f;

    //pickup shield
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUps powerUps = other.GetComponent<PlayerPowerUps>();

            if (powerUps != null)
            {
                powerUps.AddShield(duration);
                Destroy(gameObject);
            }
        }
    }
}