using System.Collections;
using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    //powerup states
    public bool shieldActive = false;
    public float damageMultiplier = 1f;
    public float speedMultiplier = 1f;

    //power boost
    public void AddPowerBoost(float multiplier, float duration)
    {
        StartCoroutine(PowerBoost(multiplier, duration));
    }

    IEnumerator PowerBoost(float multiplier, float duration)
    {
        damageMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        damageMultiplier = 1f;
    }

    //shield
    public void AddShield(float duration)
    {
        StartCoroutine(Shield(duration));
    }

    IEnumerator Shield(float duration)
    {
        shieldActive = true;
        yield return new WaitForSeconds(duration);
        shieldActive = false;
    }

    //speed boost
    public void AddSpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoost(multiplier, duration));
    }

    IEnumerator SpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedMultiplier = 1f;
    }
}