using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// vouchers page: the KELE vouchers you earned ($5 first finish, $3 first 3 stars per recipe)
/// tap one to see the code, at the counter tap Redeem twice to confirm so it cant be used again
/// same layout as the recipe book, cards from one hidden template + a detail view
/// </summary>
public class VouchersPage : MonoBehaviour
{
    [Header("List")]
    [SerializeField] private GameObject listView;
    [SerializeField] private RectTransform list;
    [SerializeField] private GameObject cardTemplate;   // Title, Body, Badge/Icon, Picture/Icon

    [Header("Voucher view")]
    [SerializeField] private GameObject detailView;
    [SerializeField] private TMP_Text detailBody;
    [SerializeField] private ScrollRect detailScroll;
    [SerializeField] private Button redeemButton;
    [SerializeField] private TMP_Text redeemLabel;

    [Header("App bar")]
    [SerializeField] private TMP_Text pageTitle;
    [SerializeField] private TMP_Text pageSubtitle;

    [Header("Look")]
    [SerializeField] private Sprite ticketSprite;
    [SerializeField] private Sprite nextSprite;
    [SerializeField] private Color readyBadge = new Color32(0xF6, 0xC9, 0x4D, 0xFF);    // Accent
    [SerializeField] private Color usedBadge = new Color32(0xE6, 0xD6, 0xB4, 0xFF);     // Line
    [SerializeField] private Color headingColor = new Color32(0xB6, 0x5A, 0x17, 0xFF);  // PrimaryDeep

    private const string ListTitle = "My vouchers";
    private const string ListSubtitle = "Earned by baking, used at KELE";
    private const string RedeemText = "Redeem at the KELE counter";

    private readonly List<GameObject> cards = new();
    private Voucher open;   // the voucher in the detail view
    private bool confirming;   // first Redeem tap asks to tap again, second one redeems
    private bool busy;

    private void Awake()
    {
        if (cardTemplate != null) cardTemplate.SetActive(false);
    }

    private void OnEnable()
    {
        CloseDetail();
        if (!DataManager.IsSignedIn)
        {
            ShowMessage("Sign in to earn vouchers", "Finish a bake while signed in to get a $5 KELE voucher.");
            return;
        }

        ShowMessage("Loading your vouchers...", "");
        DataManager.CatchUpVouchers(vouchers =>
        {
            if (this == null || !isActiveAndEnabled) return;   // page closed while loading
            BuildList(vouchers);
        });
    }

    private void BuildList(List<Voucher> vouchers)
    {
        ClearCards();
        if (vouchers.Count == 0)
        {
            ShowMessage("No vouchers yet", "Finish a bake to earn a $5 KELE voucher. Get 3 stars for an extra $3.");
            return;
        }

        foreach (Voucher voucher in vouchers)
        {
            string status = voucher.IsUsed ? "Used on " + FormatDate(voucher.redeemedAt) : "Ready to use";
            GameObject card = AddCard(voucher.title, status + "\n" + voucher.reason, voucher.IsUsed ? usedBadge : readyBadge, true);
            Voucher chosen = voucher;   // fresh copy for the lambda, one per card
            card.GetComponent<Button>().onClick.AddListener(() => OpenDetail(chosen));
        }
    }

    // card you cant tap, just a title + a line of help (loading, empty, guest)
    private void ShowMessage(string title, string body)
    {
        ClearCards();
        AddCard(title, body, usedBadge, false);
    }

    private GameObject AddCard(string title, string body, Color badge, bool tappable)
    {
        GameObject card = Instantiate(cardTemplate, list);
        card.name = "Voucher_" + cards.Count;
        card.SetActive(true);
        cards.Add(card);

        SetText(card.transform, "Title", title);
        SetText(card.transform, "Body", body);
        SetIcon(card.transform, "Badge", ticketSprite, badge);
        SetIcon(card.transform, "Picture", tappable ? nextSprite : null, Color.clear);
        Button button = card.GetComponent<Button>();
        if (button != null) button.interactable = tappable;
        return card;
    }

    private void ClearCards()
    {
        foreach (GameObject old in cards) Destroy(old);
        cards.Clear();
    }

    // ---------- detail view: one voucher, big code, Redeem button
    private void OpenDetail(Voucher voucher)
    {
        open = voucher;
        confirming = false;
        busy = false;
        string h = ColorUtility.ToHtmlStringRGB(headingColor);

        string status = voucher.IsUsed
            ? $"<color=#{h}><b>Used on {FormatDate(voucher.redeemedAt)}</b></color>\nThis voucher has been redeemed."
            : $"<color=#{h}><b>Ready to use</b></color>\nShow this screen at any KELE outlet. The staff will ask you to tap Redeem.";

        detailBody.text =
            $"<align=center><size=260%><b>${voucher.value}</b></size>\n" +
            $"<size=120%><b>KELE voucher</b></size>\n{voucher.reason}\n\n" +
            $"<size=140%><b>{voucher.code}</b></size></align>\n\n" +
            $"{status}\n\n" +
            $"<size=120%><color=#{h}><b>Earned</b></color></size>\n{FormatDate(voucher.earnedAt)}\n\n" +
            $"<size=120%><color=#{h}><b>Good to know</b></color></size>\n" +
            "One voucher per visit. Not exchangeable for cash. Each code works once.\n" +
            "<size=85%><i>A concept reward for BakeLab AR, a student project with KELE as its heritage brand.</i></size>";

        listView.SetActive(false);
        detailView.SetActive(true);
        if (redeemButton != null)
        {
            redeemButton.gameObject.SetActive(!voucher.IsUsed);
            redeemButton.interactable = true;
        }
        SetLabel(redeemLabel, RedeemText);
        SetLabel(pageTitle, voucher.title);
        SetLabel(pageSubtitle, voucher.IsUsed ? "Already used" : "Show this at the counter");
        AudioManager.Play("plop");

        Canvas.ForceUpdateCanvases();
        if (detailScroll != null) detailScroll.verticalNormalizedPosition = 1f;
    }

    /// <summary>Redeem button, first tap asks to confirm, second tap marks it used in firebase</summary>
    public void Redeem()
    {
        if (open == null || open.IsUsed || busy) return;
        if (!confirming)
        {
            confirming = true;
            SetLabel(redeemLabel, "Tap again to confirm");
            return;
        }

        busy = true;
        redeemButton.interactable = false;
        SetLabel(redeemLabel, "Redeeming...");
        Voucher voucher = open;
        DataManager.RedeemVoucher(voucher.id, ok =>
        {
            if (this == null) return;
            busy = false;
            if (!ok)
            {
                confirming = false;
                redeemButton.interactable = true;
                SetLabel(redeemLabel, "Couldn't redeem. Check your connection and try again.");
                return;
            }
            voucher.redeemedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            AudioManager.Play("chime");
            if (open == voucher) OpenDetail(voucher);   // redraw as Used
        });
    }

    private void CloseDetail()
    {
        open = null;
        if (detailView != null) detailView.SetActive(false);
        if (redeemButton != null) redeemButton.gameObject.SetActive(false);
        if (listView != null) listView.SetActive(true);
        SetLabel(pageTitle, ListTitle);
        SetLabel(pageSubtitle, ListSubtitle);
    }

    /// <summary>Back button: voucher -> list (refreshed in case one was just used) -> previous page</summary>
    public void Back()
    {
        if (detailView != null && detailView.activeSelf)
        {
            OnEnable();
            return;
        }
        if (MenuNavigator.Instance != null) MenuNavigator.Instance.Back();
    }

    // 1765512000000 -> "12 Dec 2026, 3:20 PM" in the phones time zone
    private static string FormatDate(long epochMs) =>
        DateTimeOffset.FromUnixTimeMilliseconds(epochMs).ToLocalTime().ToString("d MMM yyyy, h:mm tt");

    // ---------- small helpers (same as the recipe book)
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
