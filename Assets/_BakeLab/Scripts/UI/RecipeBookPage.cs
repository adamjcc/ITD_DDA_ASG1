using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// BakeLab_UI's Recipe book page. Lists every recipe as a card: locked ones show a padlock and
/// how to unlock them; unlocked ones open a reading view about the ingredients, the baking
/// process and KELE's story.
///
/// WHERE: on Canvas/RecipeBookPage. The cards are copies of one hidden template card.
/// The page's Back button calls Back() here: it closes the reading view first, then the page.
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

    // Every time the page opens: start on the list, and draw the cards from the latest unlocks.
    private void OnEnable()
    {
        CloseDetail();
        BuildList();

        // Bakes saved on another phone count too: if Firebase says you've baked, unlock it here.
        if (DataManager.IsSignedIn)
        {
            DataManager.LoadPlayer(profile =>
            {
                if (this == null || !isActiveAndEnabled) return;   // page closed while loading
                if (profile != null && profile.totalBakes > 0 && RecipeBook.MarkCompleted("golden_ball")) BuildList();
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
                RecipeBook.BookEntry chosen = entry;   // a fresh copy for the lambda (one per card)
                button.onClick.AddListener(() => OpenDetail(chosen));
            }
        }
    }

    // Swap the list for the reading view and fill it with the recipe's sections.
    private void OpenDetail(RecipeBook.BookEntry entry)
    {
        string heading = ColorUtility.ToHtmlStringRGB(headingColor);
        StringBuilder text = new();
        foreach (RecipeBook.BookSection section in entry.sections)
        {
            text.Append($"<size=120%><color=#{heading}><b>{section.heading}</b></color></size>\n");
            text.Append(section.body).Append("\n\n");
        }

        if (detailBody != null) detailBody.text = text.ToString().TrimEnd();
        SetLabel(pageTitle, entry.name);
        SetLabel(pageSubtitle, "From your recipe book");
        listView.SetActive(false);
        detailView.SetActive(true);
        AudioManager.Play("plop");

        // Start at the top. The layout is rebuilt first, or the scroll position is worked out
        // from the old (shorter) text.
        Canvas.ForceUpdateCanvases();
        if (detailScroll != null) detailScroll.verticalNormalizedPosition = 1f;
    }

    private void CloseDetail()
    {
        if (detailView != null) detailView.SetActive(false);
        if (listView != null) listView.SetActive(true);
        SetLabel(pageTitle, ListTitle);
        SetLabel(pageSubtitle, ListSubtitle);
    }

    /// <summary>Back button: reading view -> list -> previous page.</summary>
    public void Back()
    {
        if (detailView != null && detailView.activeSelf)
        {
            CloseDetail();
            return;
        }
        if (MenuNavigator.Instance != null) MenuNavigator.Instance.Back();
    }

    // ---------- small helpers (a missing child shouldn't stop the page)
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
