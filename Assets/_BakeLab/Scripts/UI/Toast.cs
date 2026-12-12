using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// little popup message at the top, any script can call Toast.Show("...") without a reference
/// </summary>
public class Toast : MonoBehaviour
{
    private static Toast instance;

    [SerializeField] private GameObject box;   // the pill, off in the scene
    [SerializeField] private TMP_Text label;
    [SerializeField] private float seconds = 2f;

    private Coroutine running;

    // remember this toast and start hidden
    private void Awake()
    {
        instance = this;
        if (box != null)
        {
            box.SetActive(false);
        }
    }

    // clear the ref when destroyed
    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    // static so other scripts can show a message without a reference
    public static void Show(string message)
    {
        if (instance == null || !instance.isActiveAndEnabled || instance.box == null || instance.label == null)
        {
            Debug.Log(message);
            return;
        }

        instance.ShowInternal(message);
    }

    // replace the old message and restart the timer
    private void ShowInternal(string message)
    {
        if (running != null)
        {
            StopCoroutine(running);
        }

        running = StartCoroutine(ShowRoutine(message));
    }

    // show it, wait (without freezing the game), then hide
    private IEnumerator ShowRoutine(string message)
    {
        label.text = message;
        box.SetActive(true);
        yield return new WaitForSeconds(seconds);
        box.SetActive(false);
        running = null;
    }
}
