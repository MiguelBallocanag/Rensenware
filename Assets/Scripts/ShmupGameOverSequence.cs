using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ShmupGameOverSequence : MonoBehaviour
{
    [Header("Gameplay Display")]

    [SerializeField]
    private RawImage shmupDisplay;


    [Header("Windows Attention Effect")]

    [SerializeField]
    private Image attentionFlash;

    [SerializeField]
    private int flashCount = 3;

    [SerializeField]
    private float flashOnDuration = 0.1f;

    [SerializeField]
    private float flashOffDuration = 0.12f;

    [SerializeField]
    private float shakeIntensity = 3f;


    [Header("Window Title")]

    [SerializeField]
    private TMP_Text titleBarText;


    [Header("Error Sound")]

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip errorSound;


    [Header("Blue Screen")]

    [SerializeField]
    private GameObject bsodPanel;


    [Header("Teresa's Game Over Popups")]

    [SerializeField]
    private GameObject[] tauntPopups;

    [SerializeField]
    private GameObject retryPopup;

    [SerializeField]
    private float bsodHoldDuration = 0.8f;

    [SerializeField]
    private float popupInterval = 0.5f;

    private Vector2 originalDisplayPosition;
    private string originalTitleText;
    private Coroutine sequenceCoroutine;


    private void Awake()
    {

        if (shmupDisplay != null)
        {
            originalDisplayPosition = shmupDisplay.rectTransform.anchoredPosition;
        }

        if (titleBarText != null)
        {
            originalTitleText = titleBarText.text;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (attentionFlash != null)
        {
            attentionFlash.gameObject.SetActive(false);
        }

        if (bsodPanel != null)
        {
            bsodPanel.SetActive(false);
        }

        if (tauntPopups != null)
        {
            foreach (GameObject popup in tauntPopups)
            {
                if (popup != null)
                {
                    popup.SetActive(false);
                }
            }
        }

        if (retryPopup != null)
        {
            retryPopup.SetActive(false);
        }
    }
    public void BeginSequence()
    {
        if (sequenceCoroutine != null)
        {
            return;
        }

        if (bsodPanel != null && bsodPanel.activeSelf)
        {
            return;
        }

        if (titleBarText != null)
        {
            titleBarText.text = originalTitleText + " - Critical Error";
        }

        // Start the Game Over animation.
        sequenceCoroutine =
            StartCoroutine(PlayGameOverSequence());
    }

    private IEnumerator PlayGameOverSequence()
    {

   
        audioSource.PlayOneShot(errorSound);


        for (int i = 0; i < flashCount; i++)
        {
            if (attentionFlash != null)
            {
                attentionFlash.gameObject.SetActive(true);
            }
            if (shmupDisplay != null)
            {
                Vector2 offset = new Vector2(
                    Random.Range(
                        -shakeIntensity,
                        shakeIntensity
                    ),
                    Random.Range(
                        -shakeIntensity,
                        shakeIntensity
                    )
                );

                shmupDisplay.rectTransform.anchoredPosition = originalDisplayPosition + offset;
            }

            yield return new WaitForSeconds(Mathf.Max(0.01f, flashOnDuration));

            if (attentionFlash != null)
            {
                attentionFlash.gameObject.SetActive(false);
            }

            if (shmupDisplay != null)
            {
                shmupDisplay.rectTransform.anchoredPosition = originalDisplayPosition;
            }

            yield return new WaitForSeconds(Mathf.Max(0.01f, flashOffDuration));
        }

        if (bsodPanel != null)
        {
            bsodPanel.SetActive(true);
        }

        Debug.Log("Rensenware: Fake system crash displayed.");

        yield return new WaitForSeconds(Mathf.Max(0f, bsodHoldDuration));

        if (tauntPopups != null)
        {
            foreach (GameObject popup in tauntPopups)
            {
                if (popup == null)
                {
                    continue;
                }

                popup.SetActive(true);

                //play the error sound for every popup
                if (audioSource != null && errorSound != null)
                {
                    audioSource.PlayOneShot(errorSound);
                }

                yield return new WaitForSeconds(Mathf.Max(0.05f, popupInterval));
            }
        }

        if (retryPopup != null)
        {
            retryPopup.SetActive(true);
        }
        if(audioSource != null && errorSound != null)
        {
            audioSource.PlayOneShot(errorSound);
        }
        sequenceCoroutine = null;
    }
    public void ResetSequence()
    {

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

    
        if (shmupDisplay != null)
        {
            shmupDisplay.rectTransform.anchoredPosition =
                originalDisplayPosition;
        }

        if (attentionFlash != null)
        {
            attentionFlash.gameObject.SetActive(false);
        }

        if (bsodPanel != null)
        {
            bsodPanel.SetActive(false);
        }

        if (tauntPopups != null)
        {
            foreach (GameObject popup in tauntPopups)
            {
                if (popup != null)
                {
                    popup.SetActive(false);
                }
            }
        }

        if (retryPopup != null)
        {
            retryPopup.SetActive(false);
        }

        if (titleBarText != null)
        {
            titleBarText.text = originalTitleText;
        }

        Debug.Log(
            "Rensenware: Game Over visuals reset."
        );
    }
}
