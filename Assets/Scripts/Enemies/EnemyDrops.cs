using UnityEngine;

public class EnemyDrops : MonoBehaviour
{
    //drop prefabs
    public GameObject scrapPrefab;
    public GameObject healthPrefab;
    public GameObject powerPrefab;
    public GameObject shieldPrefab;
    public GameObject speedPrefab;
    //drop chances
    public float scrapChance = 0.6f;
    public float healthChance = 0.15f;
    public float powerUpChance = 0.15f;

    //drop collectible
    public void DropCollectible()
    {
        float chance = Random.value;

        if (chance <= scrapChance)
        {
            Drop(scrapPrefab);
        }
        else if (chance <= scrapChance + healthChance)
        {
            Drop(healthPrefab);
        }
        else if (chance <= scrapChance + healthChance + powerUpChance)
        {
            DropRandomPowerUp();
        }
    }

    //drop powerup
    void DropRandomPowerUp()
    {
        int powerUp = Random.Range(0, 3);

        if (powerUp == 0)
        {
            Drop(powerPrefab);
        }
        else if (powerUp == 1)
        {
            Drop(shieldPrefab);
        }
        else
        {
            Drop(speedPrefab);
        }
    }

    //create drop
    void Drop(GameObject collectible)
    {
        if (collectible != null)
        {
            Instantiate(collectible, transform.position, Quaternion.identity);
        }
    }
}