using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fills BakeLab_UI's LeaderboardPage from Firebase every time the page opens.
/// WHERE: Add Component on LeaderboardPage. No wiring: it finds its children by name
///   (Podium/Place1..3 and ListCard/Row4..7, each with Name, Stars/Star0..2, and Time on rows).
/// Uses DataManager.LoadLeaderboard (yours to write). Until then it shows the "no scores" state.
/// </summary>
public class LeaderboardPage : MonoBehaviour
{
    private const int Slots = 7;   // 3 on the podium + 4 rows
    [SerializeField] private Color emptyStar = new Color(1f, 1f, 1f, 0.25f);

    private readonly Transform[] slots = new Transform[Slots];
    private TMP_Text note;
    private Color fullStar = Color.white;

    private void Awake()
    {
        for (int i = 0; i < Slots; i++)
        {
            slots[i] = i < 3 ? transform.Find("Podium/Place" + (i + 1)) : transform.Find("ListCard/Row" + (i + 1));
        }
        note = transform.Find("LiveNote")?.GetComponent<TMP_Text>();
        Image firstStar = slots[0] != null ? slots[0].Find("Stars/Star0")?.GetComponent<Image>() : null;
        if (firstStar != null) fullStar = firstStar.color;
    }

    private void OnEnable()
    {
        SetNote("Loading...");
        DataManager.LoadLeaderboard(Slots, Fill);
    }

    private void Fill(List<LeaderboardEntry> entries)
    {
        if (this == null || !isActiveAndEnabled) return;   // page closed while loading

        for (int i = 0; i < Slots; i++)
        {
            Transform slot = slots[i];
            if (slot == null) continue;
            bool has = i < entries.Count;
            slot.gameObject.SetActive(has);
            if (!has) continue;

            LeaderboardEntry e = entries[i];
            bool isMe = e.uid == DataManager.Uid;
            SetText(slot, "Name", isMe ? e.username + " (you)" : e.username);
            SetText(slot, "Time", FormatTime(e.bestTimeSec));
            SetStars(slot, e.bestStars);
        }

        SetNote(entries.Count > 0 ? "Top bakers, from the cloud" : "No scores yet (or you're offline).");
    }

    private void SetStars(Transform slot, int stars)
    {
        for (int s = 0; s < 3; s++)
        {
            Image star = slot.Find("Stars/Star" + s)?.GetComponent<Image>();
            if (star != null) star.color = s < stars ? fullStar : emptyStar;
        }
    }

    private static void SetText(Transform parent, string child, string text)
    {
        TMP_Text label = parent.Find(child)?.GetComponent<TMP_Text>();
        if (label != null) label.text = text;
    }

    private void SetNote(string text)
    {
        if (note != null) note.text = text;
    }

    private static string FormatTime(int seconds) => $"{seconds / 60}:{seconds % 60:00}";
}
