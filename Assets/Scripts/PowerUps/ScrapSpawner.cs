using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ScrapSpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> scrapSpawns;
    public GameObject scrap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int startingSpawnLevelParts = 16;
        for (int i = 0; i < startingSpawnLevelParts; i++)
        {
            spawnScrap();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void spawnScrap()
    {
        Transform chosenScrapSpawn = scrapSpawns[Random.Range(0, scrapSpawns.Count)].transform;
        Instantiate(scrap, chosenScrapSpawn.position, Quaternion.identity);
    }
}
