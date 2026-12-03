using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TaskbarController : MonoBehaviour
{
    [Header("Taskbar UI")]
    [SerializeField] private GameObject startMenu;
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private TMP_Text statusText;

    [Header("Game Progress")]
    [SerializeField] private int currentLevel = 1;

    private void Start()
    {
        startMenu.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        LoadGame();

        UpdateClock();
        InvokeRepeating(nameof(UpdateClock), 1f, 1f);
    }

    public void ToggleStartMenu()
    {
        startMenu.SetActive(!startMenu.activeSelf);
    }

    public void CloseStartMenu()
    {
        startMenu.SetActive(false);
    }

    private void UpdateClock()
    {
        clockText.text = DateTime.Now.ToString("h:mm tt");
    }

    public void SaveGame()
    {
        int slot = PlayerPrefs.GetInt("SelectedSaveSlot", 0);

        if (slot == 0)
        {
            for (int i = 1; i <= 3; i++)
            {
                if (!PlayerPrefs.HasKey($"Save_{i}_Level"))
                {
                    slot = i;
                    break;
                }
            }
        }

        if (slot < 1 || slot > 3)
        {
            ShowStatus("No available save slots.");
            return;
        }

        string username = PlayerPrefs.GetString(
            "Username", "Admin");

        PlayerPrefs.SetString(
            $"Save_{slot}_Username", username);

        PlayerPrefs.SetInt(
            $"Save_{slot}_Level", currentLevel);

        PlayerPrefs.SetString(
            $"Save_{slot}_Date",
            DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

        PlayerPrefs.SetInt("SelectedSaveSlot", slot);
        PlayerPrefs.Save();

        CloseStartMenu();
        ShowStatus($"Game saved to Slot {slot}.");
    }

    private void LoadGame()
    {
        int slot = PlayerPrefs.GetInt("SelectedSaveSlot", 0);

        if (slot > 0 &&
            PlayerPrefs.HasKey($"Save_{slot}_Level"))
        {
            currentLevel = PlayerPrefs.GetInt(
                $"Save_{slot}_Level");

            Debug.Log("Loaded Level " + currentLevel);
        }
    }

    public void SetCurrentLevel(int level)
    {
        currentLevel = level;
    }

    public void LogOff()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void ShutDown()
    {
        Debug.Log("Shutting down...");
        Application.Quit();
    }

    private void ShowStatus(string message)
    {
        Debug.Log(message);

        if (statusText != null)
        {
            statusText.text = message;

            CancelInvoke(nameof(ClearStatus));
            Invoke(nameof(ClearStatus), 3f);
        }
    }

    private void ClearStatus()
    {
        if (statusText != null)
            statusText.text = "";
    }
}