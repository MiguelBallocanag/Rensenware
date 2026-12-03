using UnityEngine;

public class ShmupPlayerBullet : MonoBehaviour
{
    [SerializeField] private float bulletSpeed = 12f;

    [SerializeField] private float bulletLifetime = 2f;
    [SerializeField] private int bulletDamage = 10;

    private bool hasHit = false;
    void Start()
    {
        Destroy(gameObject, bulletLifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * bulletSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if(enemy == null)
        {
            return;
        }
        hasHit = true;
        EnemyHitFlash hitFlash = enemy.GetComponent<EnemyHitFlash>();
        if(hitFlash != null)
        {
            hitFlash.Flash();
        }
        enemy.TakeDamage(Mathf.Max(1, bulletDamage));

        Destroy(gameObject);
    }
}
