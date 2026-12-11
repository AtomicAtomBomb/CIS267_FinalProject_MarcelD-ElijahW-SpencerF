using UnityEngine;

public class PowerPickup : MonoBehaviour
{
    //power settings
    public float damageMultiplier = 2f;
    public float duration = 10f;

    //pickup power
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player_ship"))
        {
            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

            if (inventory != null)
            {
                bool added = inventory.AddPowerUp("Power");

                if (added)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}