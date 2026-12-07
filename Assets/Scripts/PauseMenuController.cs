using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Window")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private RectTransform pauseWindow;
    [SerializeField] private Button restartButton;

    [Header("Information Panels")]
    [SerializeField] private GameObject tipsPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject confirmationPanel;

    [Header("Tip UI")]
    [SerializeField] private TMP_Text tipHeading;
    [SerializeField] private TMP_Text tipDescription;

    [Header("Confirmation UI")]
    [SerializeField] private TMP_Text confirmationHeading;
    [SerializeField] private TMP_Text confirmationDescription;

    [Header("Shoot 'em Up")]
    [SerializeField] private RansomWareChallengeUI challengeUI;
    [SerializeField] private ShmupPlayerLifeController playerLife;

    [Header("Audio")]
    [SerializeField] private bool pauseAudio = true;

    [Header("Music Selection")]
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private TMP_Dropdown challengeTrackDropdown;

    //stores the selected song until Resume is pressed
    private int queuedChallengeTrackIndex = -1;

    public bool IsPaused { get; private set; }

    private float previousTimeScale = 1f;
    private bool previousAudioPause;

    private enum MenuPage { Tips, Options, Confirmation }
    private enum PendingAction { None, Restart, LogOff, Quit }

    private MenuPage currentPage = MenuPage.Tips;
    private PendingAction pendingAction = PendingAction.None;

    private readonly string[] tipHeadings =
    {
        "Did you know...",
        "Helpful Tip",
        "Don't have time for this?",
        "Controls",
        "System Information"
    };

    private readonly string[] tipDescriptions =
    {
        "Hold Shift to activate Focus Mode and move with greater precision.",
        "Your character's actual hitbox is smaller than her sprite. Focus on protecting it.",
        "Just give Team 23 like 2 bitcoin instead.",
        "Use WASD or the arrow keys to move, and Space to shoot.",
        "The current process has been suspended. Resume when you are ready."
    };

    private int currentTipIndex = -1;

    private void Start()
    {
        //dont freeze the game if required ui elements are missing
        if (pauseMenu == null || pauseWindow == null ||
            restartButton == null || tipsPanel == null ||
            optionsPanel == null || confirmationPanel == null ||
            tipHeading == null || tipDescription == null ||
            confirmationHeading == null || confirmationDescription == null)
        {
            Debug.LogError(
                "PauseMenuController: Assign all pause menu UI references.",
                this
            );

            if (pauseMenu != null)
                pauseMenu.SetActive(false);

            enabled = false;
            return;
        }

        //connect the dropdown to the music selection method
        if (challengeTrackDropdown != null)
        {
            challengeTrackDropdown.onValueChanged.AddListener(QueueChallengeTrack);
        }
        
        pauseMenu.SetActive(false);
        ShowPanel(MenuPage.Tips);
    }

    private void Update()
    {
        //pause menu is available only during shmup
        if (challengeUI == null || !challengeUI.IsGameplayActive)
        {
            if (IsPaused)
            {
                ResumeGame();
            }

            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (!IsPaused)
        {
            PauseGame();
        }
        else if (currentPage != MenuPage.Tips)
        {
            ShowTips();
        }
        else
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (!isActiveAndEnabled || IsPaused ||
            challengeUI == null || !challengeUI.IsGameplayActive)
        {
            return;
        }

        previousTimeScale = Time.timeScale;
        previousAudioPause = AudioListener.pause;

        IsPaused = true;

        //clear any selection from a previous pause
        queuedChallengeTrackIndex = -1;

        Time.timeScale = 0f;

        if (pauseAudio)
        {
            AudioListener.pause = true;
        }

        pauseWindow.anchoredPosition = Vector2.zero;
        restartButton.interactable = CanRestart();

        NextTip();
        ShowTips();

        pauseMenu.SetActive(true);
        ClearSelectedObject();
    }

    public void ResumeGame()
    {
        if (!IsPaused)
        {
            return;
        }

        IsPaused = false;
        pendingAction = PendingAction.None;

        pauseMenu.SetActive(false);

        RestoreTimeAndAudio();

        //change music only if the player selected a song
        if (queuedChallengeTrackIndex >= 0 && musicManager != null)
        {
            musicManager.SelectChallengeTrack(
                queuedChallengeTrackIndex
            );
        }

        queuedChallengeTrackIndex = -1;

        ClearSelectedObject();
    }

    private void ShowPanel(MenuPage page)
    {
        currentPage = page;

        tipsPanel.SetActive(page == MenuPage.Tips);
        optionsPanel.SetActive(page == MenuPage.Options);
        confirmationPanel.SetActive(page == MenuPage.Confirmation);
    }

    public void ShowTips()
    {
        pendingAction = PendingAction.None;

        ShowPanel(MenuPage.Tips);
        ClearSelectedObject();
    }

    public void ShowOptions()
    {
        if (!IsPaused)
            return;

        pendingAction = PendingAction.None;

        ShowPanel(MenuPage.Options);

        //load challenge songs into the Audio tab
        RefreshMusicDropdown();

        ClearSelectedObject();
    }

    //fills the dropdown with song names from MusicManager
    private void RefreshMusicDropdown()
    {
        if (musicManager == null || challengeTrackDropdown == null)
        {
            return;
        }

        List<string> trackNames = new List<string>();

        for (int i = 0; i < musicManager.ChallengeTrackCount; i++)
        {
            trackNames.Add(
                musicManager.GetChallengeTrackName(i)
            );
        }

        challengeTrackDropdown.ClearOptions();
        challengeTrackDropdown.AddOptions(trackNames);

        challengeTrackDropdown.interactable = trackNames.Count > 0;

        if (trackNames.Count > 0)
        {
            //show queued song if one was selected
            //otherwise show the currently playing song
            int trackIndex = queuedChallengeTrackIndex >= 0
                ? queuedChallengeTrackIndex
                : musicManager.CurrentChallengeTrackIndex;

            challengeTrackDropdown.SetValueWithoutNotify(
                Mathf.Clamp(trackIndex, 0, trackNames.Count - 1)
            );

            challengeTrackDropdown.RefreshShownValue();
        }
    }

    //remembers the song without playing it while paused
    public void QueueChallengeTrack(int trackIndex)
    {
        if (!IsPaused || currentPage != MenuPage.Options)
        {
            return;
        }

        if (musicManager == null ||
            trackIndex < 0 ||
            trackIndex >= musicManager.ChallengeTrackCount)
        {
            return;
        }

        queuedChallengeTrackIndex = trackIndex;
    }

    public void NextTip()
    {
        currentTipIndex =
            (currentTipIndex + 1) % tipDescriptions.Length;

        tipHeading.text = tipHeadings[currentTipIndex];
        tipDescription.text = tipDescriptions[currentTipIndex];
    }

    public void RequestRestart()
    {
        if (!IsPaused || !CanRestart())
            return;

        ShowConfirmation(
            PendingAction.Restart,
            "Restart Challenge?",
            "Are you sure you want to restart?\n\n" +
            "The challenge will restart from Wave 1. Progress from this attempt will be lost."
        );
    }

    public void RequestLogOff()
    {
        if (!IsPaused)
            return;

        ShowConfirmation(
            PendingAction.LogOff,
            "Log Off?",
            "Are you sure you want to log off?\n\n" +
            "You will return to the login screen. Any unsaved progress will be lost."
        );
    }

    public void RequestQuit()
    {
        if (!IsPaused)
        {
            return;
        }

        ShowConfirmation(
            PendingAction.Quit,
            "Quit Game?",
            "Are you sure you want to quit Rensenware?\n\n" +
            "Any unsaved progress will be lost."
        );
    }

    private void ShowConfirmation(
        PendingAction action,
        string heading,
        string description)
    {
        pendingAction = action;

        confirmationHeading.text = heading;
        confirmationDescription.text = description;

        ShowPanel(MenuPage.Confirmation);
        ClearSelectedObject();
    }

    //YES AND NO BUTTONS
    public void ConfirmAction()
    {
        if (!IsPaused || currentPage != MenuPage.Confirmation)
            return;

        PendingAction action = pendingAction;
        pendingAction = PendingAction.None;

        switch (action)
        {
            case PendingAction.Restart:
                RestartChallenge();
                break;

            case PendingAction.LogOff:
                LogOff();
                break;

            case PendingAction.Quit:
                QuitGame();
                break;
        }
    }

    public void CancelAction()
    {
        if (IsPaused)
        {
            ShowTips();
        }
    }

    private bool CanRestart()
    {
        return challengeUI != null &&
            challengeUI.IsGameplayActive &&
            playerLife != null &&
            playerLife.gameObject.activeInHierarchy;
    }

    private void RestartChallenge()
    {
        if (!CanRestart())
        {
            ShowTips();
            return;
        }

        //dont apply a queued song after restarting
        queuedChallengeTrackIndex = -1;

        playerLife.RestartChallenge();
        ResumeGame();
    }

    private void LogOff()
    {
        queuedChallengeTrackIndex = -1;

        ResumeGame();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("TitleScreen");
    }

    private void QuitGame()
    {
        queuedChallengeTrackIndex = -1;

        ResumeGame();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Debug.Log("Quitting Rensenware...");
        Application.Quit();
    }

    private void ClearSelectedObject()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void RestoreTimeAndAudio()
    {
        Time.timeScale = previousTimeScale;

        if (pauseAudio)
        {
            AudioListener.pause = previousAudioPause;
        }
    }

    private void OnDisable()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        pendingAction = PendingAction.None;
        queuedChallengeTrackIndex = -1;

        RestoreTimeAndAudio();

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
    }
}
