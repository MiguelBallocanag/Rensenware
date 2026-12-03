using UnityEngine;
public class EnemyStats : MonoBehaviour{
    public int health = 100;
    public int damage = 10;
    public float speed = 3f;
    [SerializeField] private GameObject deathEffectPrefab;
    public void TakeDamage (int amount){
        if(amount <= 0 || health <= 0)
        {
            return;
        }

        health -= amount;
        
        if(health <= 0){
            health = 0;

            if(deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }
            //removes enemy when its health reaches zero
            Destroy(gameObject);
        }
    }
}