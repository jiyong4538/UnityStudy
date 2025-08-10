using System.Collections;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    [SerializeField] private float enemySpawnTime = 1f;
    [SerializeField] private int maxEnemies = 5;

    public Transform[] spawnPoints;

    private int currentEnemyCount = 0;

    private void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    private IEnumerator SpawnEnemy()
    {
        while (true)
        {
            if (currentEnemyCount < maxEnemies)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                currentEnemyCount++;
            }

            yield return new WaitForSeconds(enemySpawnTime);
        }
    }
}
