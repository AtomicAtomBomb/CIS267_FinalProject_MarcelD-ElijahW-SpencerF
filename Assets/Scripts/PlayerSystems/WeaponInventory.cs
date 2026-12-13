using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    public PlayerInventory inventory;
    //weapon types
    public enum WeaponType
    {
        None,
        Rifle,
        Minigun,
        Shotgun,
        Bomb
    }

    //weapon slots
    public WeaponType[] weapons = new WeaponType[4];

    //selected slot
    public int selectedSlot = 0;

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();
        //start with rifle
        weapons[0] = WeaponType.Rifle;
        //weapons[1] = WeaponType.Minigun;
        //weapons[2] = WeaponType.Shotgun;
        //weapons[3] = WeaponType.Bomb;

        selectedSlot = 0;
    }

    void Update()
    {
        //select weapon
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectWeapon(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && inventory.minigunPurchased == true)
        {
            SelectWeapon(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && inventory.shotgunPurchased == true)
        {
            SelectWeapon(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) && inventory.bombPurchased == true)
        {
            SelectWeapon(3);
        }
    }

    //add weapon
    public bool AddWeapon(WeaponType weapon)
    {
        if (weapon == WeaponType.None)
        {
            return false;
        }

        //check existing weapons
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == weapon)
            {
                return false;
            }
        }

        //find empty slot
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == WeaponType.None)
            {
                weapons[i] = weapon;
                return true;
            }
        }

        return false;
    }

    //select weapon
    public void SelectWeapon(int slot)
    {
        if (slot < 0 || slot >= weapons.Length)
        {
            return;
        }

        //ignore empty slot
        if (weapons[slot] == WeaponType.None)
        {
            return;
        }

        selectedSlot = slot;
    }

    //get selected weapon
    public WeaponType GetSelectedWeapon()
    {
        return weapons[selectedSlot];
    }
}