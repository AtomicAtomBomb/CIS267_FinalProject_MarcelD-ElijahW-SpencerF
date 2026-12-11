using UnityEngine;

public class ScrapPickup : MonoBehaviour
{
    //scrap amount
    public int scrapAmount = 1;

    //pickup scrap
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player_ship"))
        {
            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

            if (inventory != null)
            {
                inventory.AddScrap(scrapAmount);
                Destroy(gameObject);
            }
        }
    }
}