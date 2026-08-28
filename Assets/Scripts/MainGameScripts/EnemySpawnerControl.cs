using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerControl : MonoBehaviour
{
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] GameObject[] enemySpawns;

    private readonly List<GameObject> CurrentEnemies = new();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            for (int i = 0; i < spawnPoints.Length; i++)
            {
               CurrentEnemies.Add(Instantiate(enemySpawns[i], spawnPoints[i].position, Quaternion.identity));
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            foreach(GameObject enemy in CurrentEnemies)
            {
                if(enemy != null)
                    Destroy(enemy);
            }
            CurrentEnemies.Clear();
        }
    }
}
