using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    //scrap
    public int scrap = 0;

    //add scrap
    public void AddScrap(int amount)
    {
        scrap += amount;
        Debug.Log("scrap: " + scrap);
    }
}