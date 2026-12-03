using UnityEngine;
using TMPro;

public class ShmupLivesHUD : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private PlayerStats playerStats;
    [SerializeField]
    private TMP_Text livesText;
    private int displayedLives = -1;

    private void Awake()
    {
        if (livesText == null)
        {
            livesText = GetComponent<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        displayedLives = -1;

        RefreshLives();
    }

    private void Update()
    {
        if (playerStats == null || livesText == null)
        {
            return;
        }
            
        int currentLives = Mathf.Max(0, playerStats.health);

        if (currentLives != displayedLives)
        {
            RefreshLives();
        }
    }

    private void RefreshLives()
    {
        if (playerStats == null || livesText == null)
        {
            return;
        }
            

        displayedLives = Mathf.Max(0, playerStats.health);

        livesText.text = $"LIVES {displayedLives:D2}";
    }
}
