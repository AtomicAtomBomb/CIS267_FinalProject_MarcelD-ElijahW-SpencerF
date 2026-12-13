using UnityEngine;

public class Level : MonoBehaviour
{
    //round settings
    private int currentRound = 1;

    private int enemiesRemaining;

    //enemy systems
    private MothershipSpawner mothershipSpawner;
    private EnemyDifficulty enemyDifficulty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mothershipSpawner = FindAnyObjectByType<MothershipSpawner>();
        enemyDifficulty = FindAnyObjectByType<EnemyDifficulty>();
    }

    //track defeated enemies
    public void EnemyDefeated()
    {
        enemiesRemaining--;
        CheckRoundComplete();
    }

    //check if the round is finished
    void CheckRoundComplete()
    {
        if (enemiesRemaining <= 0)
        {
            StartNextRound();
        }
    }

    //start the next round
    void StartNextRound()
    {
        currentRound++;

        //update enemy difficulty
        if (enemyDifficulty != null)
        {
            enemyDifficulty.SetRound(currentRound);
        }

        //spawn motherships for new round
        if (mothershipSpawner != null)
        {
            mothershipSpawner.SetRound(currentRound);
            mothershipSpawner.SpawnMotherships();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}