using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    //scrap
    public int scrap = 0;

    //powerup slots
    public string powerUp1 = "";
    public string powerUp2 = "";

    //needed to show inv
    public GameObject inventory;
    public BoxCollider2D scrapCollider;
    private bool sceneLoaded = false;
    private bool gamePaused = false;
    public bool isFull = false;

    private GameObject[] invSlots;

    void Start()
    {
        Transform grid = inventory.transform.Find("InvBackground/Grid");
        invSlots = new GameObject[grid.childCount];

        for (int i = 0; i < grid.childCount; i++)
        {
            // Grabs the Scrap child inside each slot and hides it
            invSlots[i] = grid.GetChild(i).GetChild(0).gameObject;
            invSlots[i].SetActive(false);
        }

        inventory.SetActive(false);
        sceneLoaded = true;
    }

    // Update is called once per frame
    void Update()
    {
        showPauseMenu();

        if (scrap == invSlots.Length)
        {
            isFull = true;
        }
    }


    //add scrap
    public void AddScrap(int amount)
    {
        scrap += amount;
        Debug.Log("scrap: " + scrap);

        for (int i = 0; i < scrap && i < invSlots.Length; i++)
        {
            invSlots[i].SetActive(true);
        }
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

    //Show inventory screen
    public void showPauseMenu()
    {
        //look and see if the user paused the game
        if (Input.GetKeyDown(KeyCode.I) && sceneLoaded)
        {
            if (!gamePaused)
            {
                inventory.SetActive(true);
                //actually pause the game
                Time.timeScale = 0;
                gamePaused = true;
            }
            else
            {
                inventory.SetActive(false);
                Time.timeScale = 1;
                gamePaused = false;
            }
        }
    }

    //swap powerups
    public void SwapPowerUps()
    {
        if (powerUp1 == "" || powerUp2 == "")
        {
            return;
        }

        string temp = powerUp1;
        powerUp1 = powerUp2;
        powerUp2 = temp;
    }
}
