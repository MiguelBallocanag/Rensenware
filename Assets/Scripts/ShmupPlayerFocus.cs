using UnityEngine;
//slows player down when holding shift

public class ShmupPlayerFocusMode : MonoBehaviour
{
    [Header("Focus Settings")]

    //how much slower the player moves while holdiong shift
    [SerializeField]
    [Range(0.1f, 1f)]
    private float focusedSpeedMultiplier = 0.65f;

    [Header("Visual References")]

    //circle that indicates hitbox
    [SerializeField]
    private GameObject hitboxVisual;
    private PlayerStats playerStats;
    private SpriteRenderer playerSprite;
    public float SpeedMultiplier { get; private set; } = 1f;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        playerSprite = GetComponent<SpriteRenderer>();

        //keep the hitbox visible when gameplay begins.
        if (hitboxVisual != null)
        {
            hitboxVisual.SetActive(true);
        }
    }

    private void Update()
    {
        //no gameplay while pause menu is going
        if (Time.timeScale == 0f)
        {
            return;
        }
            

        bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        //check whether the player still has lives
        bool playerAlive = playerStats != null && playerStats.health > 0;

        //focus mode only works when player is alive
        bool isFocused = shiftHeld && playerAlive;

        //normal speed = 1.0 (100%).
        //focus speed = 0.65 (65%).
        SpeedMultiplier =
            isFocused ? focusedSpeedMultiplier : 1f;

        bool showHitbox = playerAlive && playerSprite != null && playerSprite.enabled;

        if (hitboxVisual != null && hitboxVisual.activeSelf != showHitbox)
        {
            hitboxVisual.SetActive(showHitbox);
        }
    }

    private void OnDisable()
    {
        //restore the default speed if focus mode stops
        SpeedMultiplier = 1f;

        if (hitboxVisual != null)
        {
            hitboxVisual.SetActive(false);
        }
    }
}
