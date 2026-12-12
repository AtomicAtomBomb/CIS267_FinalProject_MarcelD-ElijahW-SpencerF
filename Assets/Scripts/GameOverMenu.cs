using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    //game over panel
    public GameObject gameOverPanel;
    public float gameOverDelay = 2f;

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
    public void ShowGameOver()
    {
        StartCoroutine(ShowGameOverDelayed());
    }

    //wait for explosion
    IEnumerator ShowGameOverDelayed()
    {
        yield return new WaitForSeconds(gameOverDelay);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}