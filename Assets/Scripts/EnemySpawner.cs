using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Transform[] spawners;
    public GameObject enemyPrefab;
    public int currentRound = 1;
    public int aliveEnemies;
    void Start()
    {
        StartRound();
    }

    public void StartRound()
    {
        StartCoroutine(SpawnRound());
    }

    IEnumerator SpawnRound()
    {
        int enemiesToSpawn = Mathf.FloorToInt(Mathf.Pow(currentRound, 1.5f));
        aliveEnemies = enemiesToSpawn;

        for(int i = 0; i < enemiesToSpawn; i++)
        {
            Transform point = spawners[Random.Range(0, spawners.Length)];

            Instantiate(enemyPrefab, point.position, point.rotation);

            yield return new WaitForSeconds(Random.Range(0.2f, 1));
        }
    }

    public void EnemyDied()
    {
        aliveEnemies--;
        if(aliveEnemies <= 0)
        {
            NextRound();
        }
    }

    public void NextRound()
    {
        currentRound++;
        StartRound();
    }
}
