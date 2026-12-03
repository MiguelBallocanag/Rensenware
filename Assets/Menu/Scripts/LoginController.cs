using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoginController : MonoBehaviour
{
    [Header("Login Fields")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Dropdown saveStateDropdown;

    [Header("Buttons")]
    [SerializeField] private Button okButton;
    [SerializeField] private Button cancelButton;

    [Header("Feedback")]
    [SerializeField] private TMP_Text errorText;

    private void Start()
    {
        okButton.onClick.AddListener(Login);
        cancelButton.onClick.AddListener(Cancel);

        errorText.text = "";
    }

    public void Login()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        int saveSlot = saveStateDropdown.value;

        if (string.IsNullOrEmpty(username))
        {
            errorText.text = "Please enter a user name.";
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            errorText.text = "Please enter a password.";
            return;
        }

        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("SelectedSaveSlot", saveSlot);
        PlayerPrefs.Save();

        Debug.Log("Logging in as: " + username);
        Debug.Log("Selected save slot: " + saveSlot);

        SceneManager.LoadScene("Desktop");
    }

    public void Cancel()
    {
        usernameInput.text = "";
        passwordInput.text = "";
        saveStateDropdown.value = 0;
        errorText.text = "";
    }
}

