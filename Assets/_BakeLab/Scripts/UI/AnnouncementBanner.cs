using TMPro;
using UnityEngine;

/// <summary>
/// TASK 10: shows the admin's live message (Firebase config/announcement) in a small banner,
/// e.g. "Double stars this weekend!". Updates within a second when the admin changes it.
///
/// WHERE: already added on the GameHUD root, wired to SafeArea/AnnouncementBanner (top right,
///        switched OFF) and its Label. The banner has PopIn, so it bounces in when shown.
///
/// USES: DataManager.CurrentAnnouncement (string) and the static event DataManager.AnnouncementChanged.
/// Both exist now; they stay empty until you write DataManager.OnConfigChanged.
///
/// THE "LATE SUBSCRIBER" PROBLEM: the announcement may have arrived while the player was
/// still in the menu, BEFORE this script subscribed. An event only reaches current listeners,
/// so first show what's already there (CurrentAnnouncement), THEN subscribe for changes.
///
/// FUNCTIONS
///   OnEnable           : show the current text, then subscribe.
///   OnDisable          : unsubscribe.
///   ShowAnnouncement   : empty/null -> hide the banner; otherwise set the text and show it.
/// </summary>
public class AnnouncementBanner : MonoBehaviour
{
    [SerializeField] private GameObject banner;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        // TODO:
        // ShowAnnouncement(DataManager.CurrentAnnouncement);      // what's already there
        // DataManager.AnnouncementChanged += ShowAnnouncement;    // then every change
    }

    private void OnDisable()
    {
        // TODO: DataManager.AnnouncementChanged -= ShowAnnouncement;
    }

    private void ShowAnnouncement(string text)
    {
        // TODO:
        // bool has = !string.IsNullOrWhiteSpace(text);
        // if (has && label != null) label.text = text;
        // if (banner != null) banner.SetActive(has);
        // Firebase callbacks run on the main thread in Unity's SDK, so touching UI here is safe.
    }
}
