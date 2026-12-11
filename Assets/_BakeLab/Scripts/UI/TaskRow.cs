using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One row of the HUD task list (one recipe step).
/// The HUD calls Set(text, state): 0 = to do, 1 = current, 2 = done.
/// </summary>
public class TaskRow : MonoBehaviour
{
    public const int ToDo = 0, Current = 1, Done = 2;

    [SerializeField] private Image background;   // the row's rounded highlight
    [SerializeField] private Image status;       // the circle on the left
    [SerializeField] private GameObject checkIcon;   // shown when done
    [SerializeField] private GameObject nextIcon;    // shown when current
    [SerializeField] private GameObject hole;        // the empty ring when to do
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_FontAsset normalFont;
    [SerializeField] private TMP_FontAsset boldFont;

    // Theme colours (same palette as the rest of the UI).
    [SerializeField] private Color doneColor = new Color32(0xF3, 0x9A, 0x45, 0xFF);     // Primary
    [SerializeField] private Color currentColor = new Color32(0xF6, 0xC9, 0x4D, 0xFF);  // Accent
    [SerializeField] private Color todoColor = new Color32(0xE6, 0xD6, 0xB4, 0xFF);     // Line
    [SerializeField] private Color highlight = new Color32(0xFC, 0xD9, 0xB3, 0x99);     // PrimarySoft, 60%
    [SerializeField] private Color inkText = new Color32(0x25, 0x25, 0x36, 0xFF);       // Ink
    [SerializeField] private Color doneText = new Color32(0x8A, 0x53, 0x20, 0xA6);      // CrustDeep, 65%
    [SerializeField] private Color detailColor = new Color32(0xB6, 0x5A, 0x17, 0xFF);   // PrimaryDeep

    // detail is the small second line ("Sugar + Spices, then stir"); empty for none.
    public void Set(string text, string detail, int state)
    {
        if (label != null)
        {
            // <size> and <color> only change the second line; Done still strikes both through.
            label.text = string.IsNullOrEmpty(detail)
                ? text
                : $"{text}\n<size=75%><color=#{ColorUtility.ToHtmlStringRGB(detailColor)}>{detail}</color></size>";
            label.font = state == Current && boldFont != null ? boldFont : normalFont != null ? normalFont : label.font;
            label.color = state == Done ? doneText : inkText;
            label.fontStyle = state == Done ? FontStyles.Strikethrough : FontStyles.Normal;
        }

        if (status != null) status.color = state == Done ? doneColor : state == Current ? currentColor : todoColor;
        if (background != null) background.color = state == Current ? highlight : Color.clear;
        if (checkIcon != null) checkIcon.SetActive(state == Done);
        if (nextIcon != null) nextIcon.SetActive(state == Current);
        if (hole != null) hole.SetActive(state == ToDo);
    }
}
