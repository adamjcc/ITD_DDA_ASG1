using System.Collections;
using TMPro;
using UnityEngine;

public class Toast : MonoBehaviour
{
    private static Toast instance;

    [SerializeField] private GameObject box;      // the pill child. Switched OFF in the scene.
    [SerializeField] private TMP_Text label;
    [SerializeField] private float seconds = 2f;

    private Coroutine running;

    // Remember this Toast and start with the popup hidden.
    private void Awake()
    {
        instance = this;
        if (box != null)
        {
            box.SetActive(false);
        }
    }

    // Clear the reference when this Toast is destroyed.
    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    // Let other scripts show a message without needing an Inspector reference.
    public static void Show(string message)
    {
        if (instance == null || !instance.isActiveAndEnabled || instance.box == null || instance.label == null)
        {
            Debug.Log(message);
            return;
        }

        instance.ShowInternal(message);
    }

    // Replace the old message and restart the timer.
    private void ShowInternal(string message)
    {
        if (running != null)
        {
            StopCoroutine(running);
        }

        running = StartCoroutine(ShowRoutine(message));
    }

    // Show the message, wait without freezing the game, then hide the popup.
    private IEnumerator ShowRoutine(string message)
    {
        label.text = message;
        box.SetActive(true);
        yield return new WaitForSeconds(seconds);
        box.SetActive(false);
        running = null;
    }
}
