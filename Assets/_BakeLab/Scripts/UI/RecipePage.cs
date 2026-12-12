using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// recipe page: the full recipe anyone can read before baking (what you need, method, tips), opened from the menu card
/// content is Resources/Data/recipe_card_{recipeId}.json for whichever recipe is picked
/// the deeper story stays in the recipe book as a reward so the footer points there
/// </summary>
public class RecipePage : MonoBehaviour
{
    [SerializeField] private TMP_Text body;
    [SerializeField] private ScrollRect scroll;
    [SerializeField] private TMP_Text pageTitle;
    [SerializeField] private TMP_Text pageSubtitle;
    [SerializeField] private Color headingColor = new Color32(0xB6, 0x5A, 0x17, 0xFF);   // PrimaryDeep

    private void OnEnable()
    {
        // load it every time cos the player might have switched recipe on the menu
        string recipeId = RecipeChoice.Current;
        RecipeBook.BookEntry entry = RecipeBook.LoadEntry("Data/recipe_card_" + recipeId);
        if (entry == null)
        {
            if (body != null) body.text = "The recipe couldn't be loaded.";
            return;
        }

        if (pageTitle != null) pageTitle.text = entry.name;
        if (pageSubtitle != null) pageSubtitle.text = entry.subtitle;

        string footer = RecipeBook.IsUnlocked(recipeId)
            ? "<i>Read why each ingredient matters, and KELE's story, in your recipe book.</i>"
            : "<i>Finish this bake in the game to unlock its full story in your recipe book.</i>";
        if (body != null) body.text = RecipeBook.Compose(entry.sections, headingColor) + "\n\n" + footer;

        // start at the top (rebuild layout first so the scroll uses the new height)
        Canvas.ForceUpdateCanvases();
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }

    /// <summary>Back button, back to the menu</summary>
    public void Back()
    {
        if (MenuNavigator.Instance != null) MenuNavigator.Instance.Back();
    }
}
