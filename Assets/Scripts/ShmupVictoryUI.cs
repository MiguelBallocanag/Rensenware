
using UnityEngine;

public class ShmupVictoryUI : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;

    private void Awake()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void OnEnable()
    {
        TeresaBossManager.OnTeresaDefeated += ShowVictory;
    }

    private void OnDisable()
    {
        TeresaBossManager.OnTeresaDefeated -= ShowVictory;
    }

    private void ShowVictory()
    {
        if (victoryPanel == null)
        {
            Debug.LogError("Victory panel is not assigned!");
            return;
        }

        victoryPanel.SetActive(true);
        Debug.Log("Rensenware victory screen displayed!");
    }
}
