using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameWonMenu : MonoBehaviour
{
    //game over panel
    public GameObject gameWonPanel;
    public PlayerInventory pINV;
    public float gameWonDelay = 0.5f;

    //restart game
    public void PlayAgain()
    {
        SceneManager.LoadScene("SampleScene");
    }

    //return to menu
    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    //show game over
    public void showGameWon()
    {
        StartCoroutine(showGameWonDelayed());
    }

    //wait for explosion
    IEnumerator showGameWonDelayed()
    {
        yield return new WaitForSeconds(gameWonDelay);

        if (gameWonPanel != null)
        {
            gameWonPanel.SetActive(true);
        }
    }

    public void purchaseMinigun()
    {
        pINV.purchaseMinigun();
        Debug.Log("Minigun Purchased");
    }

    public void purchaseShotgun()
    {
        pINV.purchaseShotgun();
        Debug.Log("Shotgun Purchased");
    }

    public void purchaseBomb()
    {
        pINV.purchaseBomb();
        Debug.Log("Bomb Purchased");
    }
}
