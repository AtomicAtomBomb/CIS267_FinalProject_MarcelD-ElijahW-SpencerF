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

    //powerup timers
    public float powerTimeLeft = 0f;
    public float shieldTimeLeft = 0f;
    public float speedTimeLeft = 0f;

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
        if (Input.GetKeyDown(KeyCode.E) && inventory != null)
        {
            inventory.SwapPowerUps();
        }

        //update timers
        UpdateTimers();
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
        damageMultiplier = multiplier;
        powerTimeLeft = Mathf.Max(0f, duration);
    }

    //shield
    public void AddShield(float duration)
    {
        shieldTimeLeft = Mathf.Max(0f, duration);
        shieldActive = shieldTimeLeft > 0f;

        if (shieldBubble != null)
        {
            shieldBubble.SetActive(shieldActive);
        }
    }

    //speed boost
    public void AddSpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        speedTimeLeft = Mathf.Max(0f, duration);
    }

    //update powerup timers
    void UpdateTimers()
    {
        if (powerTimeLeft > 0f)
        {
            powerTimeLeft -= Time.deltaTime;

            if (powerTimeLeft <= 0f)
            {
                powerTimeLeft = 0f;
                damageMultiplier = 1f;
            }
        }

        if (shieldTimeLeft > 0f)
        {
            shieldTimeLeft -= Time.deltaTime;

            if (shieldTimeLeft <= 0f)
            {
                shieldTimeLeft = 0f;
                shieldActive = false;

                if (shieldBubble != null)
                {
                    shieldBubble.SetActive(false);
                }
            }
        }

        if (speedTimeLeft > 0f)
        {
            speedTimeLeft -= Time.deltaTime;

            if (speedTimeLeft <= 0f)
            {
                speedTimeLeft = 0f;
                speedMultiplier = 1f;
            }
        }
    }
}