using UnityEngine;
using UnityEngine.UI;

public class PauseOptionsTabs : MonoBehaviour
{
    [Header("Tab Images")]
    [SerializeField] private Image audioTabImage;
    [SerializeField] private Image controlsTabImage;
    [SerializeField] private Image gameplayTabImage;

    [Header("Tab Sprites")]
    [SerializeField] private Sprite activeTabSprite;
    [SerializeField] private Sprite inactiveTabSprite;

    [Header("Tab Lips")]
    [SerializeField] private GameObject audioTabLip;
    [SerializeField] private GameObject controlsTabLip;
    [SerializeField] private GameObject gameplayTabLip;

    [Header("Content Panels")]
    [SerializeField] private GameObject audioContent;
    [SerializeField] private GameObject controlsContent;
    [SerializeField] private GameObject gameplayContent;

    private void OnEnable()
    {
        ShowAudio();
    }

    public void ShowAudio()
    {
        SelectTab(0);
    }

    public void ShowControls()
    {
        SelectTab(1);
    }

    public void ShowGameplay()
    {
        SelectTab(2);
    }

    //changes sprites and displays the selected panel
    private void SelectTab(int tabIndex)
    {
        bool audioSelected = tabIndex == 0;
        bool controlsSelected = tabIndex == 1;
        bool gameplaySelected = tabIndex == 2;

        audioContent.SetActive(audioSelected);
        controlsContent.SetActive(controlsSelected);
        gameplayContent.SetActive(gameplaySelected);

        SetTabAppearance(audioTabImage, audioTabLip, audioSelected);
        SetTabAppearance(controlsTabImage, controlsTabLip, controlsSelected);
        SetTabAppearance(gameplayTabImage, gameplayTabLip, gameplaySelected);
    }

    //makes the active tab yellow and the others gray
    private void SetTabAppearance(Image tabImage, GameObject tabLip, bool selected)
    {
        tabImage.sprite = selected ? activeTabSprite : inactiveTabSprite;
        tabImage.color = Color.white;

        if (tabLip != null)
        {
            tabLip.SetActive(selected);
        }
    }
}
