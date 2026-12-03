
using UnityEngine;

/*
 * From on Siderum Games' Bullet.cs tutorial.
 *
 * SIDERUM CODE:
 * - Bullet movement based on its spawn position.
 * - Movement direction determined by transform.right.
 * - Timer controlled by Time.deltaTime.
 * - Automatic destruction after bullet lifetime.
 */

public class ShmupEnemyBullet : MonoBehaviour
{
    [Header("Bullet Attributes")]

    // SIDERUM:
    // How long the bullet exists before disappearing.
    [SerializeField]
    private float bulletLife = 4f;

    
    [SerializeField]
    private float speed = 4f;
    private Vector2 spawnPoint;

    private float timer = 0f;
    private bool hasHit = false;

    private void Start()
    {
        spawnPoint = transform.position;
    }

    public void Initialize(float newSpeed, float newLife)
    {
        speed = Mathf.Max(0.01f, newSpeed);
        bulletLife = Mathf.Max(0.01f, newLife);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= bulletLife)
        {
            Destroy(gameObject);
            return;
        }
        transform.position = Movement(timer);
    }

    private Vector2 Movement(float elapsedTime)
    {
        float x = elapsedTime * speed * transform.right.x;
        float y = elapsedTime * speed * transform.right.y;
        return new Vector2(x + spawnPoint.x, y + spawnPoint.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        ShmupPlayerLifeController player = other.GetComponentInParent<ShmupPlayerLifeController>();
        if (player == null)
        {
            return;
        }

        hasHit = true;

        player.TryTakeHit();
 
    }
}
