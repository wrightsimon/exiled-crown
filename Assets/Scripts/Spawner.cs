using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] float spawnTime = 10;
    float currentTime;
    [SerializeField] float spawnRadius = 5;
    Enemy enemy;
    [SerializeField] List<EnemySpawnRate> enemies = new List<EnemySpawnRate>();
    bool shouldSpawnEnemy = true;

    // Start is called before the first frame update
    void Start()
    {
        if (enemies.Count > 0) { RandomizeEnemy(); }
        currentTime = spawnTime;
    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;
        if (currentTime <= 0 && shouldSpawnEnemy)
        {
            SpawnEnemy();
            currentTime = spawnTime;
        }
    }

    void SpawnEnemy()
    {
        if (enemy)
        {
            Vector3 spawnPos = new Vector3(this.transform.position.x + Random.Range(-spawnRadius, spawnRadius), this.transform.position.y, this.transform.position.z + Random.Range(-spawnRadius, spawnRadius));
            Object.Instantiate(enemy, spawnPos, Quaternion.identity, this.transform);
        }
        shouldSpawnEnemy = false;
    }

    void RandomizeEnemy()
    {
        int maxRate = 0;
        foreach (EnemySpawnRate enemy in enemies)
        { maxRate += enemy.GetRate(); }

        int roll = Random.Range(0,maxRate);
        int weightSum = 0;

        foreach (EnemySpawnRate enemy in enemies)
        {
            weightSum += enemy.GetRate();
            if (roll < weightSum)
            {
                this.enemy = enemy.GetEnemy();
                return;
            }
        }
    }
}

[System.Serializable]
public class EnemySpawnRate
{
    [SerializeField] Enemy enemy;
    [SerializeField] int rate;

    public EnemySpawnRate(Enemy enemy, int rate)
    {
        this.enemy = enemy;
        this.rate = rate;
    }

    public Enemy GetEnemy()
    {
        return enemy;
    }

    public int GetRate()
    {
        return rate;
    }
}
