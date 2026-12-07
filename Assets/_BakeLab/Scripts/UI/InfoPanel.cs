using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    public bool IsOpen => gameObject.activeSelf; // Lets ShowInfo decide whether to toggle on or off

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
