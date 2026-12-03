using UnityEngine;
public class ShmupPlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]

    // Camera defining the playable boundaries.
    [SerializeField] private Camera shmupCamera;

    // Normal movement speed in Unity units per second.
    [SerializeField] private float moveSpeed = 5f;

    // Marisa's main SpriteRenderer.
    private SpriteRenderer playerSprite;

    // NEW: Component that detects Shift and
    // provides the current movement speed multiplier.
    private ShmupPlayerFocusMode focusMode;

    // Prevent movement before gameplay begins.
    private bool movementEnabled = false;

    private void Awake()
    {
        // Existing: Get Marisa's SpriteRenderer.
        playerSprite = GetComponent<SpriteRenderer>();

        // NEW: Find the focus mode component
        // attached to PlayerPlaceholder.
        focusMode = GetComponent<ShmupPlayerFocusMode>();
    }

    // Called by the Challenge Teresa button.
    public void BeginMovement()
    {
        movementEnabled = true;
    }

    private void Update()
    {
        // Do not process gameplay while the pause menu is open.
        if (Time.timeScale == 0f)
            return;

        // Don't move until gameplay starts.
        if (!movementEnabled || shmupCamera == null)
            return;

        // Read WASD or arrow key input.
        Vector2 input = ReadMovementInput();

        // NEW - FOCUS MODE:
        //
        // Start with Marisa's normal movement speed.
        float currentSpeed = moveSpeed;

        // If the focus mode component exists,
        // multiply movement speed by its multiplier.
        //
        // Normal: 5 * 1.00 = 5
        // Focus:  5 * 0.65 = 3.25
        if (focusMode != null)
        {
            currentSpeed *= focusMode.SpeedMultiplier;
        }

        // Calculate movement without acceleration
        // or inertia, using our adjusted speed.
        Vector2 nextPosition = CalculateNextPosition(
            transform.position,
            input,
            currentSpeed,
            Time.deltaTime
        );

        // Determine the camera's playable boundaries.
        float halfHeight = shmupCamera.orthographicSize;

        // Use the RenderTexture aspect ratio because
        // our shmup is displayed inside a RawImage.
        float aspect = shmupCamera.targetTexture != null
            ? (float)shmupCamera.targetTexture.width /
              shmupCamera.targetTexture.height
            : shmupCamera.aspect;

        float halfWidth = halfHeight * aspect;

        Vector3 cameraPosition =
            shmupCamera.transform.position;

        // Keep Marisa's sprite inside the playfield.
        Vector3 playerExtents = playerSprite != null
            ? playerSprite.bounds.extents
            : Vector3.zero;

        float minX =
            cameraPosition.x - halfWidth + playerExtents.x;

        float maxX =
            cameraPosition.x + halfWidth - playerExtents.x;

        float minY =
            cameraPosition.y - halfHeight + playerExtents.y;

        float maxY =
            cameraPosition.y + halfHeight - playerExtents.y;

        // Prevent Marisa from leaving the screen.
        float x = Mathf.Clamp(
            nextPosition.x,
            minX,
            maxX
        );

        float y = Mathf.Clamp(
            nextPosition.y,
            minY,
            maxY
        );

        // Apply the final position.
        transform.position = new Vector3(
            x,
            y,
            transform.position.z
        );
    }

    // Calculates frame-independent movement.
    //
    // Vector2.ClampMagnitude prevents diagonal
    // movement from being faster than straight movement.
    public static Vector2 CalculateNextPosition(
        Vector2 currentPosition,
        Vector2 input,
        float speed,
        float deltaTime)
    {
        Vector2 direction =
            Vector2.ClampMagnitude(input, 1f);

        return currentPosition +
               direction *
               Mathf.Max(0f, speed) *
               Mathf.Max(0f, deltaTime);
    }

    // Reads keyboard input using Unity's
    // built-in legacy Input Manager.
    private Vector2 ReadMovementInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        // Move left.
        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal -= 1f;
        }

        // Move right.
        if (Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.RightArrow))
        {
            horizontal += 1f;
        }

        // Move up.
        if (Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.UpArrow))
        {
            vertical += 1f;
        }

        // Move down.
        if (Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.DownArrow))
        {
            vertical -= 1f;
        }

        return new Vector2(horizontal, vertical);
    }
}
