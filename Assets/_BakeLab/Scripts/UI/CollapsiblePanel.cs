using UnityEngine;

/// <summary>
/// folds a panel down to just its header, the ContentSizeFitter shrinks it when the body hides
/// </summary>
public class CollapsiblePanel : MonoBehaviour
{
    [Tooltip("Everything below the header (progress bar, checklist).")]
    [SerializeField] GameObject[] body;

    [Tooltip("The arrow icon on the button. It flips to show open/closed.")]
    [SerializeField] RectTransform chevron;

    [SerializeField] bool startCollapsed = false;

    bool collapsed;

    void Start()
    {
        SetCollapsed(startCollapsed);
    }

    public void Toggle()
    {
        SetCollapsed(!collapsed);
    }

    public void SetCollapsed(bool value)
    {
        collapsed = value;
        foreach (GameObject g in body) g.SetActive(!collapsed);

        // up arrow = tap to fold, down arrow = tap to open
        if (chevron != null)
        {
            chevron.localEulerAngles = new Vector3(0, 0, collapsed ? -90 : 90);
        }
    }
}
