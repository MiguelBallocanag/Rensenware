
using System.Collections;
using UnityEngine;

public class TeresaBossAttacks : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private EnemyStats enemyStats;

    [Header("Attack Settings")]
    [SerializeField] private float bulletSpeed = 3f;
    [SerializeField] private float bulletLifetime = 6f;
    [SerializeField] private float attackInterval = 1.5f;
    [SerializeField] private int maxHealth = 300;

    private float spiralAngle;

    private void Awake()
    {
        if (enemyStats == null)
            enemyStats = GetComponent<EnemyStats>();

        if (firePoint == null)
            firePoint = transform;
    }

    private IEnumerator Start()
    {
        if (bulletPrefab == null || enemyStats == null)
        {
            Debug.LogError("Teresa: Missing bullet prefab or EnemyStats.");
            yield break;
        }

        yield return new WaitForSeconds(1f);

        while (enemyStats != null && enemyStats.health > 0)
        {
            float healthPercent =
                (float)enemyStats.health / Mathf.Max(1, maxHealth);

            if (healthPercent > 0.65f)
            {
                FireFan(7, 90f);
            }
            else if (healthPercent > 0.30f)
            {
                FireSpiral(10);
            }
            else
            {
                FireFan(11, 130f);
                FireSpiral(12);
            }

            float delay = healthPercent <= 0.30f
                ? attackInterval * 0.65f
                : attackInterval;

            yield return new WaitForSeconds(delay);
        }
    }

    private void FireFan(int count, float spread)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = -90f - spread / 2f
                + spread * i / (count - 1);

            SpawnBullet(angle);
        }
    }

    private void FireSpiral(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = spiralAngle + i * (360f / count);
            SpawnBullet(angle);
        }

        spiralAngle += 25f;
    }

    private void SpawnBullet(float angle)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            rotation
        );

        ShmupEnemyBullet projectile =
            bullet.GetComponent<ShmupEnemyBullet>();

        if (projectile != null)
            projectile.Initialize(bulletSpeed, bulletLifetime);
        else
        {
            Debug.LogError("Teresa bullet missing ShmupEnemyBullet.");
            Destroy(bullet);
        }
    }
}
