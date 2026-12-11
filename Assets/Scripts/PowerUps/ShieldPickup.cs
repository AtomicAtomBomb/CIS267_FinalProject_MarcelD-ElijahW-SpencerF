using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    //shield settings
    public float duration = 10f;

    //pickup shield
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player_ship"))
        {
            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

            if (inventory != null)
            {
                bool added = inventory.AddPowerUp("Shield");

                if (added)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}