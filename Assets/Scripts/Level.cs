using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    //enemy prefabs
    [SerializeField] private GameObject rifle_enemy;
    [SerializeField] private GameObject minigun_enemy;
    [SerializeField] private GameObject bombing_enemy;
    [SerializeField] private GameObject ramming_enemy;
    [SerializeField] private GameObject mothership_enemy;

    //round settings
    [SerializeField] private int startingEnemies = 5;
    [SerializeField] private int minEnemyIncrease = 3;
    [SerializeField] private int maxEnemyIncrease = 5;

    //spawn settings
    [SerializeField] private float spawnDelay = 1.5f;
    [SerializeField] private float spawnRange = 20f;

    private int currentRound = 1;
    private int enemiesToSpawn;
    private int enemiesRemaining;
    private bool spawning;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemiesToSpawn = Mathf.Max(startingEnemies, 5);
        StartCoroutine(SpawnRound());
    }

    //spawn enemies for the current round
    IEnumerator SpawnRound()
    {
        spawning = true;

        List<GameObject> enemies = new List<GameObject>();

        //add one of each enemy
        enemies.Add(rifle_enemy);
        enemies.Add(minigun_enemy);
        enemies.Add(bombing_enemy);
        enemies.Add(ramming_enemy);
        enemies.Add(mothership_enemy);

        //add remaining enemies based on spawn chance
        while (enemies.Count < enemiesToSpawn)
        {
            enemies.Add(ChooseEnemy());
        }

        //shuffle enemy spawn order
        for (int i = 0; i < enemies.Count; i++)
        {
            int randomIndex = Random.Range(i, enemies.Count);

            GameObject temp = enemies[i];
            enemies[i] = enemies[randomIndex];
            enemies[randomIndex] = temp;
        }

        enemiesRemaining = enemies.Count;

        foreach (GameObject enemy in enemies)
        {
            SpawnEnemy(enemy);
            yield return new WaitForSeconds(spawnDelay);
        }

        spawning = false;

        CheckRoundComplete();
    }

    //spawn an enemy at a random location
    void SpawnEnemy(GameObject enemyPrefab)
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-spawnRange, spawnRange), Random.Range(-spawnRange, spawnRange), 0f);

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    //choose an enemy based on spawn chance
    GameObject ChooseEnemy()
    {
        int chance = Random.Range(0, 100);

        if (chance < 40)
        {
            return rifle_enemy;
        }
        else if (chance < 58)
        {
            return minigun_enemy;
        }
        else if (chance < 76)
        {
            return bombing_enemy;
        }
        else if (chance < 94)
        {
            return ramming_enemy;
        }
        else
        {
            return mothership_enemy;
        }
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
        if (enemiesRemaining <= 0 && !spawning)
        {
            StartNextRound();
        }
    }

    //start the next round
    void StartNextRound()
    {
        currentRound++;

        enemiesToSpawn += Random.Range(minEnemyIncrease, maxEnemyIncrease + 1);

        StartCoroutine(SpawnRound());
    }

    // Update is called once per frame
    void Update()
    {

    }
}
