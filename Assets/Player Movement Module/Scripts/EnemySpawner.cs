using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    //public float spawnInterval = 3f;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    private void Start()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Instantiate(enemyPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
        }
        //StartCoroutine(SpawnEnemies());
    }

    //IEnumerator SpawnEnemies()
    //{
    //    while (true)
    //    {
    //        for (int i = 0; i < spawnPoints.Length; i++)
    //        {
    //            Instantiate(enemyPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
    //        }

    //        yield return new WaitForSeconds(spawnInterval);
    //    }
    //}
}
