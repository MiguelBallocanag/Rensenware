using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyDeathEffect : MonoBehaviour
{
    [SerializeField] private float duration = .25f;
    [SerializeField] private float expansion = 2f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalScale;

    private float elapsedTime = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalColor = spriteRenderer.color;
        originalScale = transform.localScale;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / Mathf.Max(.01f, duration));

        float scale = Mathf.Lerp(1f, expansion, progress);
        transform.localScale = originalScale * scale;

        Color color = originalColor;
        color.a = originalColor.a * (1f - progress);
        spriteRenderer.color = color;

        if(progress >= 1f)
        {
            Destroy(gameObject);
        }
    }

}
