using System;
using UnityEngine;

/*
 * ChronoABI Simple Wave Spawner in Unity 2D
 * https://www.youtube.com/watch?v=pKN8jVnSKyM
 *
 * CHRONOABI-INSPIRED STRUCTURE:
 * - Wave[] and currentWave.
 * - currentWaveNumber for tracking waves.
 * - Time.time and nextSpawnTime for timing.
 * - canSpawn for enabling/disabling spawning.
 * - SpawnWave() and SpawnNextWave() methods.
 */


//stores information for a single enemy wave
[Serializable]
public class Wave
{
    public string waveName = "Wave 1";

    //order of horizontal lanes to spawn in
    public int[] spawnOrder = { 0, 4, 1 };

    //delay between spawns
    public float spawnInterval = 1.5f;
}


public class ShmupEnemySpawner : MonoBehaviour
{
    [Header("Enemy References")]

    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private Transform enemiesContainer;

    [SerializeField]
    private Transform playerTarget;


    [Header("Spawn Settings")]

    [SerializeField]
    private float spawnY = 4.4f;

    [SerializeField]
    private float timeBetweenWaves = 2f;


    [Header("Wave Settings")]

    public Wave[] waves = { new Wave() };


    private readonly float[] spawnPoints =
    { -3.1f, -2.1f, 0f, 2.1f, 3.1f};

    private Wave currentWave;

    private int currentWaveNumber = 0;

    private float nextSpawnTime;
    private bool canSpawn = false;
    private int spawnedEnemies = 0;

    private bool waveStarted = false;
    private float nextWaveTime;

    private bool waitingForNextWave = false;
    public void StartFirstWave()
    {
        if (waveStarted)
        {
            return;
        }


        if (enemyPrefab == null || enemiesContainer == null)
        {
            Debug.LogError("EnemySpawner: Missing prefab or container!");

            return;
        }


        if (waves == null ||
            waves.Length == 0 ||
            waves[0] == null ||
            waves[0].spawnOrder == null ||
            waves[0].spawnOrder.Length == 0)
        {
            Debug.LogError("EnemySpawner: No valid first wave!");

            return;
        }
        if (playerTarget == null)
        {
            Debug.LogWarning("EnemySpawner: Player Target is missing!");
        }
        currentWaveNumber = 0;
        currentWave = waves[currentWaveNumber];
        spawnedEnemies = 0;
        nextSpawnTime = Time.time;
        waitingForNextWave = false;
        canSpawn = true;
        waveStarted = true;

        Debug.Log("Rensenware: Starting " + currentWave.waveName);
    }


    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        if (waitingForNextWave &&
            Time.time >= nextWaveTime)
        {
            waitingForNextWave = false;
            SpawnNextWave();
        }
        SpawnWave();
    }


    private void SpawnWave()
    {
        if (!canSpawn || Time.time < nextSpawnTime)
        {
            return;
        }

        int laneIndex = currentWave.spawnOrder[spawnedEnemies];

        if (laneIndex >= 0 && laneIndex < spawnPoints.Length)
        {
            float xPosition = spawnPoints[laneIndex];

            Vector3 spawnPosition = transform.TransformPoint(new Vector3(xPosition, spawnY, 0f));


            GameObject enemy = Instantiate(
                enemyPrefab,
                spawnPosition,
                Quaternion.identity,
                enemiesContainer
            );

            ShmupEnemyMovement movement =
                enemy.GetComponent<ShmupEnemyMovement>();

            if (movement != null)
            {
                movement.BeginMovement();
            }
            else
            {
                Debug.LogWarning("Spawned enemy missing " + "ShmupEnemyMovement!");
            }

            ShmupEnemyBulletSpawner bulletSpawner =
                enemy.GetComponentInChildren
                    <ShmupEnemyBulletSpawner>();

            if (bulletSpawner != null)
            {
                bulletSpawner.Initialize(playerTarget);
            }
            else
            {
                Debug.LogWarning(
                    "Spawned enemy missing " +
                    "ShmupEnemyBulletSpawner!"
                );
            }
        }
        else
        {
            Debug.LogWarning(
                "Invalid enemy spawn lane: " +
                laneIndex
            );
        }
        spawnedEnemies++;

        nextSpawnTime = Time.time + Mathf.Max(0.1f, currentWave.spawnInterval);

        if (spawnedEnemies >=
            currentWave.spawnOrder.Length)
        {
            canSpawn = false;


            if (currentWaveNumber + 1 < waves.Length)
            {
                nextWaveTime =
                    Time.time +
                    Mathf.Max(0f, timeBetweenWaves);

                waitingForNextWave = true;
            }
        }
    }

    private void SpawnNextWave()
    {
        //stop if no additional wave exists.
        if (currentWaveNumber + 1 >= waves.Length)
        {
            return;
        }


        currentWaveNumber++;

        currentWave = waves[currentWaveNumber];


        if (currentWave == null ||
            currentWave.spawnOrder == null ||
            currentWave.spawnOrder.Length == 0)
        {
            canSpawn = false;

            Debug.LogWarning(
                "EnemySpawner: Next wave is empty!"
            );

            return;
        }
        spawnedEnemies = 0;

        nextSpawnTime = Time.time;

    
        canSpawn = true;

        Debug.Log(
            "Starting " + currentWave.waveName);
    }
    public void RestartWaves()
    {
        canSpawn = false;

        waitingForNextWave = false;
        waveStarted = false;


        currentWaveNumber = 0;
        currentWave = null;
        spawnedEnemies = 0;


        nextSpawnTime = 0f;
        nextWaveTime = 0f;

        StartFirstWave();
    }
}
