using UnityEngine;

/*
 * ShmupEnemyBulletSpawner.cs
 *
 * Based on Siderum Games' BulletSpawner.cs tutorial.
 *
 * SIDERUM CODE PRESERVED:
 * - Separate bullet and spawner components.
 * - SpawnerType enum for different shooting modes.
 * - Configurable bullet prefab, speed, and lifetime.
 * - Firing-rate timer using Time.deltaTime.
 * - Fire() method instantiates a bullet.
 * - Pass speed and lifetime to the spawned bullet.
 *
 * RENSENWARE CHANGES:
 * - Replaced Spin with Aimed for the first enemy.
 * - Calculate a direction toward Marisa at firing time.
 * - Initialize() receives Marisa's Transform.
 * - Enemies cannot shoot until gameplay starts.
 * - Bullet rotation is set when instantiated.
 *
 * IMPORTANT:
 * Aimed bullets are NOT homing bullets.
 * They aim at Marisa's position when fired,
 * then travel in a straight line.
 */

public class ShmupEnemyBulletSpawner : MonoBehaviour
{
    // SIDERUM: Use an enum to select shooting behavior.
    // RENSENWARE: Aimed replaces Spin for now.
    private enum SpawnerType
    {
        Straight,
        Aimed
    }

    [Header("Bullet Attributes")]

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletLife = 4f;
    [SerializeField] private float speed = 4f;

    [Header("Spawner Attributes")]

    [SerializeField] private SpawnerType spawnerType =
        SpawnerType.Aimed;

    [SerializeField] private float firingRate = 1.5f;

    // SIDERUM: Timer determines when to fire.
    private float timer = 0f;

    // RENSENWARE: Reference to Marisa.
    private Transform playerTarget;

    // RENSENWARE: Enemy cannot shoot before
    // the gameplay spawner initializes it.
    private bool canFire = false;

    // RENSENWARE: Called by ShmupEnemySpawner
    // immediately after creating an enemy.
    public void Initialize(Transform target)
    {
        playerTarget = target;

        if (bulletPrefab == null)
        {
            Debug.LogWarning(
                "EnemyBulletSpawner: Missing bullet prefab!"
            );
            return;
        }

        if (spawnerType == SpawnerType.Aimed &&
            playerTarget == null)
        {
            Debug.LogWarning(
                "EnemyBulletSpawner: Missing player target!"
            );
            return;
        }

        timer = 0f;
        canFire = true;
    }

    private void Update()
    {
        // Do not process gameplay while the pause menu is open.
        if (Time.timeScale == 0f)
            return;

        // RENSENWARE: Only run after initialization.
        if (!canFire)
            return;

        // SIDERUM: Increase firing timer every frame.
        timer += Time.deltaTime;

        // SIDERUM: Fire when timer reaches firing rate.
        if (timer >= Mathf.Max(0.1f, firingRate))
        {
            Fire();
            timer = 0f;
        }
    }

    private void Fire()
    {
        if (bulletPrefab == null)
            return;

        // RENSENWARE: Straight means directly down.
        Vector2 direction = Vector2.down;

        if (spawnerType == SpawnerType.Aimed &&
            playerTarget != null)
        {
            // RENSENWARE: Calculate direction from
            // the enemy's FirePoint to Marisa.
            direction =
                (Vector2)playerTarget.position -
                (Vector2)transform.position;

            // Avoid a zero-length direction.
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = Vector2.down;
            }
            else
            {
                direction.Normalize();
            }
        }

        // RENSENWARE: Convert the direction into
        // a Z rotation. This makes transform.right
        // point toward the firing direction.
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        Quaternion bulletRotation =
            Quaternion.Euler(0f, 0f, angle);

        // SIDERUM: Instantiate the bullet at
        // the spawner's position.
        //
        // RENSENWARE: Use the calculated rotation,
        // rather than rotating the spawner itself.
        GameObject spawnedBullet = Instantiate(
            bulletPrefab,
            transform.position,
            bulletRotation
        );

        // SIDERUM: Configure the created bullet.
        // RENSENWARE: Use Initialize() instead of
        // directly modifying public variables.
        ShmupEnemyBullet bullet =
            spawnedBullet.GetComponent<ShmupEnemyBullet>();

        if (bullet != null)
        {
            bullet.Initialize(speed, bulletLife);
        }
        else
        {
            Debug.LogError(
                "Spawned bullet is missing ShmupEnemyBullet!"
            );

            Destroy(spawnedBullet);
        }
    }
}
