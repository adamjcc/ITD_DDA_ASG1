using System;
using System.Collections.Generic;
using Firebase.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fills BakeLab_UI's ProfilePage from Firebase every time the page opens.
/// WHERE: Add Component on ProfilePage. No wiring: it finds PlayerName, PlayerEmail,
///   StatsCard/{Bakes,BestStars,BestTime}/Value and RecentCard/Bake0..2 by name.
/// Guests (not signed in) see a "sign in to save" state instead.
/// Uses DataManager.LoadPlayer (yours to write) and LoadRecentBakes (done).
/// </summary>
public class ProfilePage : MonoBehaviour
{
    private const int RecentRows = 3;
    [SerializeField] private Color emptyStar = new Color(1f, 1f, 1f, 0.25f);

    private readonly Transform[] rows = new Transform[RecentRows];
    private Color fullStar = Color.white;

    private void Awake()
    {
        for (int i = 0; i < RecentRows; i++) rows[i] = transform.Find("RecentCard/Bake" + i);
        Image firstStar = rows[0] != null ? rows[0].Find("Stars/Star0")?.GetComponent<Image>() : null;
        if (firstStar != null) fullStar = firstStar.color;
    }

    private void OnEnable()
    {
        if (!DataManager.IsSignedIn)
        {
            SetText(transform, "PlayerName", "Guest baker");
            SetText(transform, "PlayerEmail", "Sign in to save your stars and bakes.");
            SetStats("-", "-", "-");
            ShowRecent(new List<BakeResult>());
            return;
        }

        SetText(transform, "PlayerName", "Loading...");
        SetText(transform, "PlayerEmail", FirebaseAuth.DefaultInstance.CurrentUser.Email);
        SetStats("-", "-", "-");

        DataManager.LoadPlayer(profile =>
        {
            if (this == null || !isActiveAndEnabled) return;   // page closed while loading
            if (profile == null)
            {
                SetText(transform, "PlayerName", "Baker");
                return;
            }
            SetText(transform, "PlayerName", profile.username);
            SetStats(profile.totalBakes.ToString(),
                     profile.bestStars.ToString(),
                     profile.bestTimeSec > 0 ? FormatTime(profile.bestTimeSec) : "-");
        });

        DataManager.LoadRecentBakes(RecentRows, bakes =>
        {
            if (this == null || !isActiveAndEnabled) return;
            ShowRecent(bakes);
        });
    }

    private void SetStats(string bakes, string bestStars, string bestTime)
    {
        SetText(transform, "StatsCard/Bakes/Value", bakes);
        SetText(transform, "StatsCard/BestStars/Value", bestStars);
        SetText(transform, "StatsCard/BestTime/Value", bestTime);
    }

    // Fill the 3 recent rows. With no bakes, row 0 becomes a friendly empty state.
    private void ShowRecent(List<BakeResult> bakes)
    {
        for (int i = 0; i < RecentRows; i++)
        {
            Transform row = rows[i];
            if (row == null) continue;

            if (i < bakes.Count)
            {
                row.gameObject.SetActive(true);
                SetText(row, "Text/Name", "Golden pineapple balls");
                SetText(row, "Text/When", WhenText(bakes[i].completedAt) + ", " + FormatTime(bakes[i].timeSec));
                SetStars(row, bakes[i].stars);
            }
            else if (i == 0)
            {
                row.gameObject.SetActive(true);
                SetText(row, "Text/Name", "No bakes yet");
                SetText(row, "Text/When", DataManager.IsSignedIn ? "Finish a bake to see it here" : "Guest bakes aren't saved");
                SetStars(row, 0);
            }
            else
            {
                row.gameObject.SetActive(false);
            }
        }
    }

    private void SetStars(Transform row, int stars)
    {
        for (int s = 0; s < 3; s++)
        {
            Image star = row.Find("Stars/Star" + s)?.GetComponent<Image>();
            if (star != null) star.color = s < stars ? fullStar : emptyStar;
        }
    }

    // "Today", "Yesterday" or "6 Dec", in the phone's time zone.
    private static string WhenText(long epochMs)
    {
        DateTime when = DateTimeOffset.FromUnixTimeMilliseconds(epochMs).LocalDateTime;
        int daysAgo = (DateTime.Now.Date - when.Date).Days;
        return daysAgo == 0 ? "Today" : daysAgo == 1 ? "Yesterday" : when.ToString("d MMM");
    }

    private static void SetText(Transform parent, string path, string text)
    {
        TMP_Text label = parent.Find(path)?.GetComponent<TMP_Text>();
        if (label != null) label.text = text;
    }

    private static string FormatTime(int seconds) => $"{seconds / 60}:{seconds % 60:00}";
}
