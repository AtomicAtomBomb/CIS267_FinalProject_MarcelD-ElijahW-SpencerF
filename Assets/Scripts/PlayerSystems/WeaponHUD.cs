using UnityEngine;
using UnityEngine.UI;

public class WeaponHUD : MonoBehaviour
{
    //weapon inventory
    public WeaponInventory inventory;

    //weapon icons
    public Image[] weaponIcons = new Image[4];

    //alpha settings
    public float selectedAlpha = 225f / 255f;
    public float unselectedAlpha = 155f / 255f;

    void Update()
    {
        if (inventory == null) return;

        //update weapon icons
        for (int i = 0; i < weaponIcons.Length; i++)
        {
            if (weaponIcons[i] == null) continue;

            //hide empty slots
            if (i >= inventory.weapons.Length || inventory.weapons[i] == WeaponInventory.WeaponType.None)
            {
                weaponIcons[i].enabled = false;
                continue;
            }

            weaponIcons[i].enabled = true;

            //set icon alpha
            Color color = weaponIcons[i].color;

            if (i == inventory.selectedSlot)
            {
                color.a = selectedAlpha;
            }
            else
            {
                color.a = unselectedAlpha;
            }

            weaponIcons[i].color = color;
        }
    }
}