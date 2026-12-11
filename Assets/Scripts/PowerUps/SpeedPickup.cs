using UnityEngine;

public class SpeedPickup : MonoBehaviour
{
    //speed settings
    public float speedMultiplier = 1.5f;
    public float duration = 10f;

    //pickup speed
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player_ship"))
        {
            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

            if (inventory != null)
            {
                bool added = inventory.AddPowerUp("Speed");

                if (added)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}