using System.Collections;
using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    //powerup states
    public bool shieldActive = false;
    public float damageMultiplier = 1f;
    public float speedMultiplier = 1f;

    //powerup settings
    public float powerMultiplier = 2f;
    public float speedBoostMultiplier = 1.5f;
    public float powerUpDuration = 10f;

    //shield bubble
    public GameObject shieldBubble;

    private PlayerInventory inventory;

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();

        //hide shield
        if (shieldBubble != null)
        {
            shieldBubble.SetActive(false);
        }
    }

    void Update()
    {
        //use powerup
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UsePowerUp();
        }

        //swap powerups
        if (Input.GetKeyDown(KeyCode.E))
        {
            inventory.SwapPowerUps();
        }
    }

    //use stored powerup
    void UsePowerUp()
    {
        if (inventory == null) return;

        string powerUp = inventory.UsePowerUp();

        if (powerUp == "Power")
        {
            AddPowerBoost(powerMultiplier, powerUpDuration);
        }
        else if (powerUp == "Shield")
        {
            AddShield(powerUpDuration);
        }
        else if (powerUp == "Speed")
        {
            AddSpeedBoost(speedBoostMultiplier, powerUpDuration);
        }
    }

    //power boost
    public void AddPowerBoost(float multiplier, float duration)
    {
        StartCoroutine(PowerBoost(multiplier, duration));
    }

    IEnumerator PowerBoost(float multiplier, float duration)
    {
        damageMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        damageMultiplier = 1f;
    }

    //shield
    public void AddShield(float duration)
    {
        StartCoroutine(Shield(duration));
    }

    IEnumerator Shield(float duration)
    {
        shieldActive = true;

        if (shieldBubble != null)
        {
            shieldBubble.SetActive(true);
        }

        yield return new WaitForSeconds(duration);

        shieldActive = false;

        if (shieldBubble != null)
        {
            shieldBubble.SetActive(false);
        }
    }

    //speed boost
    public void AddSpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoost(multiplier, duration));
    }

    IEnumerator SpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedMultiplier = 1f;
    }
}