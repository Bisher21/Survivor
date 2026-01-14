using UnityEngine;
using System.Collections.Generic;

using NUnit.Framework;
public class EnemySpawner : MonoBehaviour
{
    public int waveNum;
    public List<Wave> waves;
    public Transform minPos;
    public Transform maxPos;
 

     [System.Serializable]
    public class Wave
    {

        public GameObject Enemy;
        public float spawnInterval;
        public float spawnTimer;
        public int enemiesPerWave;
        public int spawnedEnemiesCounter;
    }
    void Update()
    {
        if (PlayerController.instance.gameObject.activeSelf)
        {
            waves[waveNum].spawnTimer += Time.deltaTime;
            if (waves[waveNum].spawnTimer > waves[waveNum].spawnInterval)
            {

                waves[waveNum].spawnTimer = 0;
                spawnEnemy();
            }

            if (waves[waveNum].spawnedEnemiesCounter >= waves[waveNum].enemiesPerWave)
            {
                waves[waveNum].spawnedEnemiesCounter = 0;
                if (waves[waveNum].spawnInterval > 0.17f)
                {
                    waves[waveNum].spawnInterval *= 0.8f;
                }
                waveNum++;
            }
            if (waveNum >= waves.Count)
            {
                waveNum = 0;
            }
        } 
    }

    private void spawnEnemy()
    {
        Instantiate(waves[waveNum].Enemy, RandomSpawnPoint(), transform.rotation);
        waves[waveNum].spawnedEnemiesCounter++;
    }

    private Vector2 RandomSpawnPoint()
    {
        Vector2 spawnPoint;
        if (Random.Range(0f, 1f) > 0.5f)
        {
            spawnPoint.x = Random.Range(minPos.position.x, maxPos.position.x);

            if (Random.Range(0f, 1f) > 0.5f)
            {
                spawnPoint.y = minPos.position.y;
            }
            else
            {
                spawnPoint.y = maxPos.position.y;
            }

        }
        else
        {
            spawnPoint.y = Random.Range(minPos.position.y, maxPos.position.y);

            if (Random.Range(0f, 1f) > 0.5f)
            {
                spawnPoint.x = minPos.position.x;
            }
            else
            {
                spawnPoint.x = maxPos.position.x;
            }
        }
            return spawnPoint;
    }
}
 