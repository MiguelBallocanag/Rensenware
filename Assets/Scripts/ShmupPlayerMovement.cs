using UnityEngine;

public class ShmupPlayerMovement : MonoBehaviour
{
    [SerializeField] private Camera shmupCamera;


    [SerializeField] private float moveSpeed = 5f;

    private SpriteRenderer playerSprite;

    private Animator animator;

    private ShmupPlayerFocusMode focusMode;

 
    private bool movementEnabled = false;

    private void Awake()
    {
        playerSprite = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();


        focusMode = GetComponent<ShmupPlayerFocusMode>();
    }


    public void BeginMovement()
    {
        movementEnabled = true;


        if (animator != null)
        {
            animator.SetInteger("HorizontalDirection", 0);
        }
    }

    private void Update()
    {
        if (!movementEnabled || shmupCamera == null)
        {
            return;
        }
            


        Vector2 input = ReadMovementInput();


        if (animator != null)
        {
            int horizontalDirection = 0;

            if (input.x < 0f)
            {
                horizontalDirection = -1;
            }
            else if (input.x > 0f)
            {
                horizontalDirection = 1;
            }

            animator.SetInteger(
                "HorizontalDirection",
                horizontalDirection
            );
        }

        float currentSpeed = moveSpeed;

        if (focusMode != null)
        {
            currentSpeed *= focusMode.SpeedMultiplier;
        }


        Vector2 nextPosition = CalculateNextPosition(
            transform.position,
            input,
            currentSpeed,
            Time.deltaTime
        );

   
        float halfHeight = shmupCamera.orthographicSize;

        float aspect = shmupCamera.targetTexture != null
            ? (float)shmupCamera.targetTexture.width /
              shmupCamera.targetTexture.height
            : shmupCamera.aspect;

        float halfWidth = halfHeight * aspect;

        Vector3 cameraPosition = shmupCamera.transform.position;

        Vector3 playerExtents = playerSprite != null
            ? playerSprite.bounds.extents
            : Vector3.zero;

        float minX = cameraPosition.x - halfWidth + playerExtents.x;
        float maxX = cameraPosition.x + halfWidth - playerExtents.x;

        float minY = cameraPosition.y - halfHeight + playerExtents.y;
        float maxY = cameraPosition.y + halfHeight - playerExtents.y;

        float x = Mathf.Clamp(nextPosition.x, minX, maxX);
        float y = Mathf.Clamp(nextPosition.y, minY, maxY);

        transform.position = new Vector3(
            x,
            y,
            transform.position.z
        );
    }

    public static Vector2 CalculateNextPosition(
        Vector2 currentPosition,
        Vector2 input,
        float speed,
        float deltaTime)
    {
        Vector2 direction = Vector2.ClampMagnitude(input, 1f);

        return currentPosition +
               direction *
               Mathf.Max(0f, speed) *
               Mathf.Max(0f, deltaTime);
    }

    private Vector2 ReadMovementInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal -= 1f;
        }

        if (Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.RightArrow))
        {
            horizontal += 1f;
        }


        if (Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.UpArrow))
        {
            vertical += 1f;
        }

        if (Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.DownArrow))
        {
            vertical -= 1f;
        }

        return new Vector2(horizontal, vertical);
    }
}
