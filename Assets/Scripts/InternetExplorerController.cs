
using UnityEngine;
using TMPro;

public class InternetExplorerController : MonoBehaviour
{
    [Header("Browser UI")]
    [SerializeField] private TMP_Text addressText;
    [SerializeField] private GameObject homePage;
    [SerializeField] private GameObject rensenwarePage;
    [SerializeField] private GameObject shmupPreviewPage;


    public void OpenBrowser()
    {
        gameObject.SetActive(true);
    }

    public void CloseBrowser()
    {
        gameObject.SetActive(false);
    }

    public void OpenRensenware()
    {
        if (homePage != null)
            homePage.SetActive(false);

        if (rensenwarePage != null)
            rensenwarePage.SetActive(true);

        if (addressText != null)
            addressText.text = "https://www.rensenware.com";
    }


public void GoHome()
{
    if (homePage != null)
        homePage.SetActive(true);

    if (rensenwarePage != null)
        rensenwarePage.SetActive(false);

    if (shmupPreviewPage != null)
        shmupPreviewPage.SetActive(false);

    if (addressText != null)
        addressText.text = "https://www.";
}


public void OpenShmupPreview()
{
    if (homePage != null)
        homePage.SetActive(false);

    if (rensenwarePage != null)
        rensenwarePage.SetActive(false);

    if (shmupPreviewPage != null)
        shmupPreviewPage.SetActive(true);
}

}
