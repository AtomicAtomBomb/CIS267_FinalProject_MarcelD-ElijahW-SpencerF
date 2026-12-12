using UnityEngine;
using UnityEngine.UI;

public class PowerUpDisplay : MonoBehaviour
{
    //inventory
    public PlayerInventory inventory;

    //slot images
    public Image icon1;
    public Image icon2;

    //powerup sprites
    public Sprite powerSprite;
    public Sprite shieldSprite;
    public Sprite speedSprite;

    //alpha settings
    public float selectedAlpha = 225f / 255f;
    public float unselectedAlpha = 155f / 255f;

    void Update()
    {
        if (inventory == null) return;

        //update icons
        UpdateIcon(icon1, inventory.powerUp1, selectedAlpha);
        UpdateIcon(icon2, inventory.powerUp2, unselectedAlpha);
    }

    //set powerup icon
    void UpdateIcon(Image icon, string powerUp, float alpha)
    {
        if (icon == null) return;

        if (powerUp == "Power")
        {
            icon.sprite = powerSprite;
        }
        else if (powerUp == "Shield")
        {
            icon.sprite = shieldSprite;
        }
        else if (powerUp == "Speed")
        {
            icon.sprite = speedSprite;
        }
        else
        {
            icon.sprite = null;
        }

        //hide empty icon
        icon.enabled = icon.sprite != null;

        //set transparency
        Color color = icon.color;
        color.a = alpha;
        icon.color = color;
    }
}