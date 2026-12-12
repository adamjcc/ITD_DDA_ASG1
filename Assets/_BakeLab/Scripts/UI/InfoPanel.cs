using TMPro;
using UnityEngine;

/// <summary>the small info card above an ingredient (name + description)</summary>
public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    public bool IsOpen => gameObject.activeSelf;   // so ShowInfo knows whether to open or close it

    public void Show(string title, string body)
    {
        gameObject.SetActive(true);
        titleText.text = title;
        bodyText.text = body;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}