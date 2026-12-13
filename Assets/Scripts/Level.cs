//using System.Numerics;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private GameObject rifle_enemy;
    [SerializeField] private GameObject minigun_enemy;
    [SerializeField] private GameObject bombing_enemy;
    [SerializeField] private GameObject ramming_enemy;
    [SerializeField] private GameObject mothership_enemy;
    private int mothership_count = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < Random.Range(5, 11); ++i)
        {
             Instantiate(ramming_enemy, new Vector3(Random.Range(-1000, 1000), Random.Range(-1000, 1000), 0), Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
