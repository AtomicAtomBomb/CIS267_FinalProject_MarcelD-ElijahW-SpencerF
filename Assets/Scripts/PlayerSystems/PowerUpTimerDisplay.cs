using UnityEngine;
using TMPro;

public class PowerUpTimerDisplay : MonoBehaviour
{
    //powerup system
    public PlayerPowerUps powerUps;

    //timer text
    public TMP_Text timerText;

    void Update()
    {
        if (powerUps == null || timerText == null)
        {
            return;
        }

        //clear timer
        string display = "";

        //power timer
        if (powerUps.powerTimeLeft > 0f)
        {
            display += "<color=#E63946>POWER: " + powerUps.powerTimeLeft.ToString("F1") + "s</color>\n";
        }

        //shield timer
        if (powerUps.shieldTimeLeft > 0f)
        {
            display += "<color=#2980FF>SHIELD: " + powerUps.shieldTimeLeft.ToString("F1") + "s</color>\n";
        }

        //speed timer
        if (powerUps.speedTimeLeft > 0f)
        {
            display += "<color=#FFD60A>SPEED: " + powerUps.speedTimeLeft.ToString("F1") + "s</color>";
        }

        //update display
        timerText.text = display;
    }
}