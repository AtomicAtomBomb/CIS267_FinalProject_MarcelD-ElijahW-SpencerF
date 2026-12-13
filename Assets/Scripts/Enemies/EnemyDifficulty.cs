using UnityEngine;

public class EnemyDifficulty : MonoBehaviour
{
    //round settings
    public int currentRound = 1;

    //health settings
    public float healthIncrease = 0.10f;

    //damage settings
    public float damageIncrease = 0.05f;

    //spawn settings
    public float spawnSpeedIncrease = 0.5f;
    public float minimumSpawnRate = 2f;

    //health multiplier
    public float GetHealthMultiplier()
    {
        return 1f + (currentRound - 1) * healthIncrease;
    }

    //damage multiplier
    public float GetDamageMultiplier()
    {
        return 1f + (currentRound - 1) * damageIncrease;
    }

    //spawn rate
    public float GetSpawnRate(float startingRate)
    {
        return Mathf.Max(minimumSpawnRate, startingRate - (currentRound - 1) * spawnSpeedIncrease);
    }

    //update round difficulty
    public void SetRound(int round)
    {
        currentRound = Mathf.Max(1, round);
    }
}