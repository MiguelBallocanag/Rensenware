
using System.Reflection;
using UnityEngine;
using System;

public class TeresaBossManager : MonoBehaviour
{
    public static event Action OnTeresaDefeated;
    [Header("References")]
    [SerializeField] private ShmupEnemySpawner waveSpawner;
    [SerializeField] private Transform enemiesContainer;
    [SerializeField] private GameObject teresaBossPrefab;

    [Header("Boss Settings")]
    [SerializeField] private float bossSpawnY = 3.5f;

    private GameObject activeBoss;
    private bool bossSpawned;

    private FieldInfo waveNumberField;
    private FieldInfo canSpawnField;
    private FieldInfo waitingField;
    private FieldInfo waveStartedField;
    private FieldInfo spawnedEnemiesField;

    private void Awake()
    {
        if (waveSpawner == null)
            waveSpawner = GetComponent<ShmupEnemySpawner>();

        if (waveSpawner == null)
        {
            Debug.LogError("Teresa: Missing wave spawner.");
            enabled = false;
            return;
        }

        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var type = typeof(ShmupEnemySpawner);

        waveNumberField = type.GetField("currentWaveNumber", flags);
        canSpawnField = type.GetField("canSpawn", flags);
        waitingField = type.GetField("waitingForNextWave", flags);
        waveStartedField = type.GetField("waveStarted", flags);
        spawnedEnemiesField = type.GetField("spawnedEnemies", flags);

        if (waveNumberField == null || canSpawnField == null ||
            waitingField == null || waveStartedField == null ||
            spawnedEnemiesField == null)
        {
            Debug.LogError("Teresa: Wave spawner fields not found.");
            enabled = false;
        }
    }

    private void Update()
    {
        
if (Time.timeScale == 0f)
    return;

// Teresa was spawned and has now been destroyed.
if (bossSpawned)
{
if (activeBoss == null)
    {
        Debug.Log("TERESA DEFEATED - VICTORY!");

        bossSpawned = false;

        OnTeresaDefeated?.Invoke();

        enabled = false;
}

    return;
}

if (enemiesContainer == null || teresaBossPrefab == null)
    return;


        if (waveSpawner.waves == null ||
            waveSpawner.waves.Length == 0)
            return;

        bool started = (bool)waveStartedField.GetValue(waveSpawner);
        bool spawning = (bool)canSpawnField.GetValue(waveSpawner);
        bool waiting = (bool)waitingField.GetValue(waveSpawner);
        int wave = (int)waveNumberField.GetValue(waveSpawner);
        int count = (int)spawnedEnemiesField.GetValue(waveSpawner);

        if (!started || spawning || waiting)
            return;

        if (wave != waveSpawner.waves.Length - 1)
            return;

        Wave finalWave = waveSpawner.waves[wave];

        if (finalWave == null || finalWave.spawnOrder == null ||
            count < finalWave.spawnOrder.Length)
            return;

        if (enemiesContainer.childCount > 0)
            return;

        SpawnBoss();
    }

    private void SpawnBoss()
    {
        bossSpawned = true;

        Vector3 position = waveSpawner.transform.TransformPoint(
            new Vector3(0f, bossSpawnY, 0f)
        );

        activeBoss = Instantiate(
            teresaBossPrefab,
            position,
            Quaternion.identity,
            enemiesContainer
        );

        Debug.Log("Teresa final boss spawned!");
    }

    public void ResetBoss()
    {
        if (activeBoss != null)
            Destroy(activeBoss);

        activeBoss = null;
        bossSpawned = false;
    }
}
