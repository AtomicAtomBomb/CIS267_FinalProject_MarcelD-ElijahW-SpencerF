using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    //scrap
    public int scrap = 0;

    //powerup slots
    public string powerUp1 = "";
    public string powerUp2 = "";

    //add scrap
    public void AddScrap(int amount)
    {
        scrap += amount;
        Debug.Log("scrap: " + scrap);
    }

    //add powerup
    public bool AddPowerUp(string powerUp)
    {
        if (powerUp1 == "")
        {
            powerUp1 = powerUp;
            Debug.Log("powerup 1: " + powerUp1);
            return true;
        }

        if (powerUp2 == "")
        {
            powerUp2 = powerUp;
            Debug.Log("powerup 2: " + powerUp2);
            return true;
        }

        Debug.Log("powerup inventory full");
        return false;
    }

    //remove first powerup
    public string UsePowerUp()
    {
        if (powerUp1 == "")
        {
            return "";
        }

        string usedPowerUp = powerUp1;
        powerUp1 = powerUp2;
        powerUp2 = "";

        return usedPowerUp;
    }
}
