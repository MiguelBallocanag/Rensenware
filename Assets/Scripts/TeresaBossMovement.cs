
using UnityEngine;

public class TeresaBossMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float moveRange = 2.5f;

    private Vector3 startingPosition;
    private float timeElapsed;

    private void Start()
    {
        startingPosition = transform.localPosition;
    }

    private void Update()
    {
        timeElapsed += Time.deltaTime;

        float xOffset =
            Mathf.Sin(timeElapsed * moveSpeed) * moveRange;

        transform.localPosition =
            startingPosition + new Vector3(xOffset, 0f, 0f);
    }
}
