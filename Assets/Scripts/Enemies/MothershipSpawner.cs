using System.Collections.Generic;
using UnityEngine;

public class MothershipSpawner : MonoBehaviour
{
    //mothership settings
    public GameObject mothershipPrefab;
    public Transform player;

    //spawn settings
    public float minSpawnDistance = 30f;
    public float maxSpawnDistance = 45f;
    public float minMothershipSpacing = 15f;

    //round settings
    public int startingMotherships = 1;
    public float additionalMothershipChance = 0.33f;

    private int currentRound = 1;
    private int mothershipCount;

    private List<Vector3> mothershipPositions = new List<Vector3>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("player_ship");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        mothershipCount = startingMotherships;
        SpawnMotherships();
    }

    //spawn motherships
    public void SpawnMotherships()
    {
        if (player == null || mothershipPrefab == null)
        {
            return;
        }

        mothershipPositions.Clear();

        for (int i = 0; i < mothershipCount; i++)
        {
            Vector3 spawnPosition = Vector3.zero;
            bool validPosition = false;

            //find a position away from other motherships
            for (int attempt = 0; attempt < 100; attempt++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                float distance = Random.Range(minSpawnDistance, maxSpawnDistance);

                spawnPosition = player.position + new Vector3(direction.x, direction.y, 0f) * distance;

                validPosition = true;

                foreach (Vector3 position in mothershipPositions)
                {
                    if (Vector3.Distance(spawnPosition, position) < minMothershipSpacing)
                    {
                        validPosition = false;
                        break;
                    }
                }

                if (validPosition)
                {
                    break;
                }
            }

            if (validPosition)
            {
                Instantiate(mothershipPrefab, spawnPosition, Quaternion.identity);
                mothershipPositions.Add(spawnPosition);
            }
        }
    }

    //prepare next round
    public void SetRound(int round)
    {
        if (round <= currentRound)
        {
            return;
        }

        for (int i = currentRound; i < round; i++)
        {
            if (Random.value < additionalMothershipChance)
            {
                mothershipCount++;
            }
        }

        currentRound = round;
    }
}