using UnityEditor;
using UnityEngine;

public class GuiButtonHandler : MonoBehaviour
{
    public GameObject inventory;
    private bool sceneLoaded = false;
    private bool gamePaused = false;

    private Transform scrap1;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory.SetActive(false);
        sceneLoaded = true;

        scrap1 = inventory.transform.Find("InvBackground/Grid/InvSlot0/Scrap");

        if (scrap1 != null)
        {
            scrap1.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        showPauseMenu();
    }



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
}
