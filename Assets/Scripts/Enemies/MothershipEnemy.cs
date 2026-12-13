using UnityEngine;

public class MothershipEnemy : MonoBehaviour
{
    //enemy settings
    public Transform player;

    //spawning
    [SerializeField] private GameObject rifle_enemy;
    [SerializeField] private GameObject minigun_enemy;
    [SerializeField] private GameObject bombing_enemy;
    [SerializeField] private GameObject ramming_enemy;

    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public float spawnRate = 5f;

    //enemy limit
    public int maxEnemies = 30;
    private static int activeEnemies = 0;

    private float nextSpawnTime;
    private EnemyDifficulty difficulty;
    private float startingSpawnRate;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("player_ship");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        //get difficulty settings
        difficulty = FindAnyObjectByType<EnemyDifficulty>();
        startingSpawnRate = spawnRate;

        nextSpawnTime = Time.time + spawnRate;
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }

        //face player
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //spawn enemies
        if (Time.time >= nextSpawnTime)
        {
            if (activeEnemies < maxEnemies)
            {
                SpawnEnemy();
            }

            if (difficulty != null)
            {
                spawnRate = difficulty.GetSpawnRate(startingSpawnRate);
            }

            nextSpawnTime = Time.time + spawnRate;
        }
    }

    //create enemy
    void SpawnEnemy()
    {
        if (spawnPoint1 == null || spawnPoint2 == null)
        {
            return;
        }

        int chance = Random.Range(0, 100);
        GameObject enemy;

        if (chance < 40)
        {
            enemy = rifle_enemy;
        }
        else if (chance < 60)
        {
            enemy = minigun_enemy;
        }
        else if (chance < 80)
        {
            enemy = bombing_enemy;
        }
        else
        {
            enemy = ramming_enemy;
        }

        if (enemy == null)
        {
            return;
        }

        //choose spawn point
        Transform spawnPoint = Random.Range(0, 2) == 0 ? spawnPoint1 : spawnPoint2;

        Instantiate(enemy, spawnPoint.position, Quaternion.identity);
        activeEnemies++;
    }

    //remove defeated enemy from count
    public static void EnemyDestroyed()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
    }

    //increase spawn speed
    public void IncreaseSpawnSpeed(float amount)
    {
        spawnRate = Mathf.Max(0.5f, spawnRate - amount);
    }
}