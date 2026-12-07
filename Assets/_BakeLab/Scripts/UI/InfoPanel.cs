using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    public bool IsOpen => gameObject.activeSelf; // Lets ShowInfo decide whether to toggle on or off

    public void Show(string title, string body)
    {

    }

    public void Hide()
    {

    }
}
