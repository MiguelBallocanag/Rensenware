using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyStats))]
public class ShmupEnemyMovement : MonoBehaviour
{
 [SerializeField] private float despawnY = -6f;
 private bool movementEnabled = false;

 private Rigidbody2D rb;
 private EnemyStats enemyStats;

 private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyStats = GetComponent<EnemyStats>();
    }

    public void BeginMovement()
    {
        movementEnabled = true;
    }

    private void FixedUpdate()
    {
        if (!movementEnabled)
        {
            return;
        }
        
        if(transform.localPosition.y <= despawnY)
        {
            Destroy(gameObject);
            return;
        }

        float speed = Mathf.Max(0f, enemyStats.speed);
        Vector2 nextPosition = rb.position + Vector2.down * speed * Time.fixedDeltaTime;
        
        rb.MovePosition(nextPosition);

    }
}
