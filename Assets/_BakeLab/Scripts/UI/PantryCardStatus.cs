using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The little status chip on a pantry card: "Needed", "Next" or "In bowl".
/// The HUD decides the state; this only paints it.
/// </summary>
public class PantryCardStatus : MonoBehaviour
{
    public const int Needed = 0, Next = 1, InBowl = 2;

    [SerializeField] private string ingredientId;
    [SerializeField] private Image chip;
    [SerializeField] private TMP_Text label;

    [SerializeField] private Color inBowlColor = new Color32(0xF3, 0x9A, 0x45, 0xFF);  // Primary
    [SerializeField] private Color nextColor = new Color32(0xF6, 0xC9, 0x4D, 0xFF);    // Accent
    [SerializeField] private Color neededColor = new Color32(0xFF, 0xFD, 0xF8, 0xEB);  // Card, 92%

    public string IngredientId => ingredientId;

    public void Set(int state)
    {
        if (chip != null)
        {
            chip.color = state == InBowl ? inBowlColor : state == Next ? nextColor : neededColor;
            // "Next" is a shorter word, so its chip is narrower (matches the mockup).
            RectTransform r = chip.rectTransform;
            r.sizeDelta = new Vector2(state == Next ? 120f : 160f, r.sizeDelta.y);
        }
        if (label != null) label.text = state == InBowl ? "In bowl" : state == Next ? "Next" : "Needed";
    }
}
