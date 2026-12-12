using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// the recipe book page. each recipe is a card, locked ones show a padlock and how to unlock,
/// unlocked ones open a reading view (ingredients, how its made, KELEs story)
/// cards are copies of one hidden template card
/// </summary>
public class RecipeBookPage : MonoBehaviour
{
    [Header("List")]
    [SerializeField] private GameObject listView;
    [SerializeField] private RectTransform list;
    [SerializeField] private GameObject cardTemplate;   // Title, Body, Badge/Icon, Picture/Icon

    [Header("Reading view")]
    [SerializeField] private GameObject detailView;
    [SerializeField] private TMP_Text detailBody;
    [SerializeField] private ScrollRect detailScroll;
    [SerializeField] private GameObject arButton;   // "See it in AR", opens BakeLab_View with this recipe

    [Header("App bar")]
    [SerializeField] private TMP_Text pageTitle;
    [SerializeField] private TMP_Text pageSubtitle;

    [Header("Look")]
    [SerializeField] private Sprite lockSprite;
    [SerializeField] private Sprite bookSprite;
    [SerializeField] private Sprite nextSprite;
    [SerializeField] private Color unlockedBadge = new Color32(0xF3, 0x9A, 0x45, 0xFF);   // Primary
    [SerializeField] private Color lockedBadge = new Color32(0xE6, 0xD6, 0xB4, 0xFF);     // Line
    [SerializeField] private Color headingColor = new Color32(0xB6, 0x5A, 0x17, 0xFF);    // PrimaryDeep

    private const string ListTitle = "Recipe book";
    private const string ListSubtitle = "Finish a bake to unlock its story";

    private RecipeBook.BookData book;
    private readonly List<GameObject> cards = new();

    private void Awake()
    {
        book = RecipeBook.Load();
        if (cardTemplate != null) cardTemplate.SetActive(false);
    }

    // every time the page opens start on the list and redraw the cards with the latest unlocks
    private void OnEnable()
    {
        CloseDetail();
        BuildList();

        // bakes saved on another phone count too, a leaderboard row means youve finished that recipe
        foreach (string recipeId in RecipeChoice.All)
        {
            DataManager.LoadMyBest(recipeId, best =>
            {
                if (this == null || !isActiveAndEnabled) return;   // page closed while loading
                if (best != null && RecipeBook.MarkCompleted(recipeId)) BuildList();
            });
        }
    }

    private void BuildList()
    {
        foreach (GameObject old in cards) Destroy(old);
        cards.Clear();
        if (book == null || book.entries == null || cardTemplate == null) return;

        foreach (RecipeBook.BookEntry entry in book.entries)
        {
            bool open = entry.available && RecipeBook.IsUnlocked(entry.id);
            GameObject card = Instantiate(cardTemplate, list);
            card.name = "Recipe_" + entry.id;
            card.SetActive(true);
            cards.Add(card);

            SetText(card.transform, "Title", entry.name);
            SetText(card.transform, "Body", open ? entry.subtitle : entry.lockedHint);
            SetIcon(card.transform, "Badge", open ? bookSprite : lockSprite, open ? unlockedBadge : lockedBadge);
            SetIcon(card.transform, "Picture", open ? nextSprite : null, Color.clear);

            Button button = card.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = open;
                RecipeBook.BookEntry chosen = entry;   // fresh copy for the lambda, one per card
                button.onClick.AddListener(() => OpenDetail(chosen));
            }
        }
    }

    // swap the list for the reading view and fill in the recipes sections
    private void OpenDetail(RecipeBook.BookEntry entry)
    {
        if (detailBody != null) detailBody.text = RecipeBook.Compose(entry.sections, headingColor);
        SetLabel(pageTitle, entry.name);
        SetLabel(pageSubtitle, "From your recipe book");
        listView.SetActive(false);
        detailView.SetActive(true);
        // remember the recipe so the AR viewer shows the same one
        RecipeChoice.Current = entry.id;
        if (arButton != null) arButton.SetActive(true);
        AudioManager.Play("plop");

        // start at the top, rebuild the layout first or the scroll position gets worked out from the old shorter text
        Canvas.ForceUpdateCanvases();
        if (detailScroll != null) detailScroll.verticalNormalizedPosition = 1f;
    }

    private void CloseDetail()
    {
        if (detailView != null) detailView.SetActive(false);
        if (listView != null) listView.SetActive(true);
        if (arButton != null) arButton.SetActive(false);
        SetLabel(pageTitle, ListTitle);
        SetLabel(pageSubtitle, ListSubtitle);
    }

    /// <summary>Back button: reading view -> list -> previous page</summary>
    public void Back()
    {
        if (detailView != null && detailView.activeSelf)
        {
            CloseDetail();
            return;
        }
        if (MenuNavigator.Instance != null) MenuNavigator.Instance.Back();
    }

    // ---------- small helpers (a missing child shouldnt break the page)
    private static void SetText(Transform root, string child, string text)
    {
        TMP_Text label = root.Find(child)?.GetComponent<TMP_Text>();
        if (label != null) label.text = text;
    }

    private static void SetIcon(Transform root, string child, Sprite sprite, Color circle)
    {
        Transform holder = root.Find(child);
        if (holder == null) return;
        Image icon = holder.Find("Icon")?.GetComponent<Image>();
        if (icon != null)
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
        }
        Image background = holder.GetComponent<Image>();
        if (background != null && circle != Color.clear) background.color = circle;
        holder.gameObject.SetActive(sprite != null);
    }

    private static void SetLabel(TMP_Text label, string text)
    {
        if (label != null) label.text = text;
    }
}
