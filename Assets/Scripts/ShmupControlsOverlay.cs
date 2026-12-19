
using System.Collections;
using UnityEngine;

public class ShmupControlsOverlay : MonoBehaviour
{
    [SerializeField] private GameObject overlayPanel;
    [SerializeField] private float displayDuration = 5f;

    private Coroutine displayRoutine;

    private void Awake()
    {
        if (overlayPanel != null)
            overlayPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (overlayPanel != null)
            displayRoutine = StartCoroutine(DisplayControls());
    }

    private void OnDisable()
    {
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        if (overlayPanel != null)
            overlayPanel.SetActive(false);
    }

    private IEnumerator DisplayControls()
    {
        overlayPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(displayDuration);

        overlayPanel.SetActive(false);
        displayRoutine = null;
    }
}
