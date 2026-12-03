using System.Collections;
using UnityEngine;

public class EnemyHitFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer enemySprite;
    [SerializeField] private float flashDuration;

    private Color originalColor;

    private Coroutine flashCoroutine;

    private void Awake()
    {
        if(enemySprite == null)
        {
            enemySprite = GetComponent<SpriteRenderer>();
        }
        if(enemySprite != null)
        {
            originalColor = enemySprite.color;
        }
    }
    public void Flash()
    {
        if(enemySprite == null)
        {
            return;
        }
        if(flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(FlashRoutine());

    }
    private IEnumerator FlashRoutine()
    {
        enemySprite.color = Color.white;
        yield return new WaitForSeconds(Mathf.Max(.01f, flashDuration));

        if(enemySprite != null)
        {
            enemySprite.color = originalColor;
        }
        flashCoroutine = null;
    }
}
