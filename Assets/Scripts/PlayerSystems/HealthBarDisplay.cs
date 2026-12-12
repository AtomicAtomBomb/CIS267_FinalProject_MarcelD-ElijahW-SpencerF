using UnityEngine;
using UnityEngine.UI;

public class HealthBarDisplay : MonoBehaviour
{
    //player health
    public PlayerHealth playerHealth;

    //health bar
    public Slider healthBar;

    void Update()
    {
        //check health bar
        if (healthBar == null)
        {
            return;
        }

        //player died
        if (playerHealth == null)
        {
            healthBar.value = 0;

            if (healthBar.fillRect != null)
            {
                Image fillImage = healthBar.fillRect.GetComponent<Image>();

                if (fillImage != null)
                {
                    fillImage.enabled = false;
                }
            }

            return;
        }

        //update health bar
        healthBar.maxValue = playerHealth.maxHealth;
        healthBar.value = playerHealth.currentHealth;

        //hide fill at zero
        if (healthBar.fillRect != null)
        {
            Image fillImage = healthBar.fillRect.GetComponent<Image>();

            if (fillImage != null)
            {
                fillImage.enabled = playerHealth.currentHealth > 0;
            }
        }
    }
}