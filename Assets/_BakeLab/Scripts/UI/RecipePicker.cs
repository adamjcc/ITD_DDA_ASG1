using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// the menus todays recipe card, 2 tabs to pick balls or tarts. sets RecipeChoice.Current which the whole game reads
/// </summary>
public class RecipePicker : MonoBehaviour
{
    [SerializeField] private TMP_Text recipeName;   // "Golden pineapple balls"
    [SerializeField] private TMP_Text recipeInfo;   // "6 ingredients, ..."
    [SerializeField] private Image ballsTab;
    [SerializeField] private Image tartsTab;

    [Header("Look")]
    [SerializeField] private Color selectedTab = new Color32(0xF3, 0x9A, 0x45, 0xFF);   // Primary
    [SerializeField] private Color idleTab = new Color32(0xFF, 0xF4, 0xE0, 0xFF);       // Cream
    [SerializeField] private Color selectedText = Color.white;
    [SerializeField] private Color idleText = new Color32(0xB6, 0x5A, 0x17, 0xFF);      // PrimaryDeep

    // every time the menu shows, in case the recipe book changed the recipe
    private void OnEnable()
    {
        Refresh();
    }

    public void PickBalls()
    {
        Pick(RecipeChoice.Balls);
    }

    public void PickTarts()
    {
        Pick(RecipeChoice.Tarts);
    }

    private void Pick(string recipeId)
    {
        if (RecipeChoice.Current == recipeId) return;

        RecipeChoice.Current = recipeId;
        AudioManager.Play("plop");
        Refresh();
    }

    private void Refresh()
    {
        bool tarts = RecipeChoice.IsTarts;
        recipeName.text = RecipeChoice.NameOf(RecipeChoice.Current);
        recipeInfo.text = tarts
            ? "6 ingredients, a jam-topped pastry"
            : "6 ingredients, jam wrapped in pastry";

        Style(ballsTab, !tarts);
        Style(tartsTab, tarts);
    }

    private void Style(Image tab, bool selected)
    {
        tab.color = selected ? selectedTab : idleTab;
        TMP_Text label = tab.GetComponentInChildren<TMP_Text>();
        if (label != null) label.color = selected ? selectedText : idleText;
    }
}
