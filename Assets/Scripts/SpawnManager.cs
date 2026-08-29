using UnityEngine;


public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private float spawnRangeX = 3.0f;
    [SerializeField] private float spawnHeight = 2.0f;
    [SerializeField] private float minSpawnHeight = 11.0f;
    [SerializeField] private int spawnAmount = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnBall();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SpawnBall()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomHeight = minSpawnHeight + Random.Range(-spawnHeight, spawnHeight);

        Vector3 spawnPosition = new Vector3(
            randomX,
            randomHeight,
            0f
        );

        Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
    }
}
