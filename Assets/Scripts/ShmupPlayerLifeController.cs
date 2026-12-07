using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class ShmupPlayerLifeController : MonoBehaviour
{
    [Header("Recovery Settings")]

    [SerializeField]
    private float invulnerabilityDuration = 1.5f;


    [Header("Game References")]

    [SerializeField]
    private ShmupEnemySpawner enemySpawner;

    [SerializeField]
    private Transform enemiesContainer;


    [Header("Game Over Sequence")]

    //controls the flash, BSOD, title change,
    [SerializeField]
    private ShmupGameOverSequence gameOverSequence;

    private PlayerStats playerStats;
    private SpriteRenderer playerSprite;
    private ShmupPlayerMovement playerMovement;
    private ShmupPlayerShooting playerShooting;

    private Collider2D playerHitbox;
    private SpriteRenderer[] playerSprites;

    //tracks which sprites were originally enabled use this to restore them on Retry.
    private bool[] initialSpriteVisibility;
    private int startingLives;

    //player position on respawn
    private Vector3 respawnPosition;

    //time when player become vulnerable again
    private float invulnerableUntil = 0f;
    private bool gameOver = false;

    [Header("Music")]
    [SerializeField] private MusicManager musicManager;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        playerSprite = GetComponent<SpriteRenderer>();
        playerMovement = GetComponent<ShmupPlayerMovement>();
        playerShooting = GetComponentInChildren<ShmupPlayerShooting>();
        playerHitbox = GetComponent<Collider2D>();


        //save values so Retry can restore them.
        startingLives = Mathf.Max(1, playerStats.health);

        respawnPosition = transform.position;

        playerSprites = GetComponentsInChildren<SpriteRenderer>(true);

        initialSpriteVisibility = new bool[playerSprites.Length];

        for (int i = 0; i < playerSprites.Length; i++)
        {
            initialSpriteVisibility[i] = playerSprites[i].enabled;
        }
    }


    private void Update()
    {
        if (gameOver || playerSprite == null)
        {
            return;           
        }

        //player flashes to show invul time
        if (Time.time < invulnerableUntil)
        {
            playerSprite.enabled = Mathf.FloorToInt(Time.time * 10f) % 2 == 0;
        }
        else
        {
            playerSprite.enabled = true;
        }
    }


    //called by ShmupEnemyBullet.OnTriggerEnter2D()
    //when the player takes a hit
    public void TryTakeHit()
    {
        //ignore hits after game over
        if (gameOver || playerStats.health <= 0)
        {
            return;
        }
            

        //ignore hits during temporary invulnerability
        if(Time.time < invulnerableUntil)
        {
            return;           
        }

        playerStats.TakeDamage(1);

        Debug.Log(
            "Lives remaining: " + playerStats.health);


        //prevent additional damage for 1.5 seconds.
        invulnerableUntil = Time.time + invulnerabilityDuration;


        //checks if all lives are gone
        if (playerStats.health <= 0)
        {
            HandleGameOver();
            return;
        }


        //return to original position since still has more lives
        transform.position = respawnPosition;
    }


    //called when player loses all their lives
    private void HandleGameOver()
    {
        gameOver = true;

        Debug.Log("GAME OVER");

        if (musicManager != null)
        {
            musicManager.StopMusic();
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }


        if (playerShooting != null)
        {
            playerShooting.enabled = false;
        }


        //hid player sprite
        foreach (SpriteRenderer sprite in playerSprites)
        {
            if (sprite != null)
            {
                sprite.enabled = false;
            }
        }

        if (playerHitbox != null)
        {
            playerHitbox.enabled = false;
        }


        //stop new enemy waves from spawning
        if (enemySpawner != null)
        {
            enemySpawner.enabled = false;
        }


        //stop existing enemies from moving or shooting
        if (enemiesContainer != null)
        {
            ShmupEnemyMovement[] movements =
                enemiesContainer.GetComponentsInChildren
                    <ShmupEnemyMovement>();

            foreach(ShmupEnemyMovement movement in movements)
            {
                if(movement != null)
                {
                    movement.enabled = false;
                }
            }


            ShmupEnemyBulletSpawner[] shooters = enemiesContainer.GetComponentsInChildren<ShmupEnemyBulletSpawner>();

            foreach(ShmupEnemyBulletSpawner shooter in shooters)
            {
                if(shooter != null)
                {
                    shooter.enabled = false;
                }
            }
        }

        //blue screens on death
        if (gameOverSequence != null)
        {
            gameOverSequence.BeginSequence();
        }
        else
        {
            Debug.LogWarning(
                "Game Over Sequence is not assigned!"
            );
        }
    }


    //restarts from wave 1
    public void RetryChallenge()
    {
        if (!gameOver)
        {
            return;           
        }

        RestartChallenge();
    }

    public void RestartChallenge()
    {

        //remove all popups
        if (gameOverSequence != null)
        {
            gameOverSequence.ResetSequence();
        }

        //remove projectiles from the previous attempt.
        ClearProjectiles();
        //remove remaining enemies
        ClearEnemies();


        //restore player health
        playerStats.health = startingLives;


        //return player to the spawn position
        transform.position = respawnPosition;


        //remove the previous invul timer
        invulnerableUntil = 0f;

        gameOver = false;


        //restore player sprites
        for (int i = 0; i < playerSprites.Length; i++)
        {
            if (playerSprites[i] != null)
            {
                playerSprites[i].enabled = initialSpriteVisibility[i];
            }
        }

        //enable hitbox
        if (playerHitbox != null)
        {
            playerHitbox.enabled = true;
        }

        //enable movement
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
            playerMovement.BeginMovement();
        }


        //enable shooting
        if (playerShooting != null)
        {
            playerShooting.enabled = true;
            playerShooting.BeginShooting();
        }


        //restart enemy spawning from Wave 1.
        if (enemySpawner != null)
        {
            enemySpawner.enabled = true;
            enemySpawner.RestartWaves();
        }


        Debug.Log("Rensenware: Challenge restarted.");
        if (musicManager != null)
        {
            musicManager.RestartChallengePlaylist();
        }
    }


    //clear projectiles on retry
    private void ClearProjectiles()
    {
        // Find every enemy bullet.
        ShmupEnemyBullet[] enemyBullets = FindObjectsByType<ShmupEnemyBullet>(FindObjectsSortMode.None);

        foreach (ShmupEnemyBullet bullet in enemyBullets)
        {
            if(bullet != null)
            {
                bullet.gameObject.SetActive(false);
                Destroy(bullet.gameObject);
            }
        }


        //find every player bullet.
        ShmupPlayerBullet[] playerBullets = FindObjectsByType<ShmupPlayerBullet>(FindObjectsSortMode.None);

        foreach (ShmupPlayerBullet bullet in playerBullets)
        {
            if (bullet != null)
            {
                bullet.gameObject.SetActive(false);
                Destroy(bullet.gameObject);
            }
        }
    }


    //clear enemies on death
    private void ClearEnemies()
    {
        if(enemiesContainer == null)
        {
            return;
        }
            

        for(int i = enemiesContainer.childCount - 1; i >= 0; i--)
        {
            enemiesContainer.GetChild(i).gameObject.SetActive(false);
            Destroy(enemiesContainer.GetChild(i).gameObject);
        }
    }
}
