using TMPro;
using UnityEngine;

/// <summary>
/// TASK 10: shows the admin's live message (Firebase config/announcement) in a small banner,
/// e.g. "Double stars this weekend!". Updates within a second when the admin changes it.
///
/// WHERE: on the GameHUD root, wired to SafeArea/AnnouncementBanner (switched OFF, has PopIn) and its Label.
///
/// THE "LATE SUBSCRIBER" PROBLEM: the announcement may have arrived while the player was still
/// in the menu, BEFORE this script subscribed. An event only reaches current listeners, so first
/// show what's already there (CurrentAnnouncement), THEN subscribe for changes.
/// </summary>
public class AnnouncementBanner : MonoBehaviour
{
    [SerializeField] private GameObject banner;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        ShowAnnouncement(DataManager.CurrentAnnouncement);   // what's already there
        DataManager.AnnouncementChanged += ShowAnnouncement;  // then every change
    }

    private void OnDisable()
    {
        DataManager.AnnouncementChanged -= ShowAnnouncement;
    }

    // Empty -> hide the banner; otherwise set the text and show it.
    private void ShowAnnouncement(string text)
    {
        bool has = !string.IsNullOrWhiteSpace(text);
        if (has && label != null) label.text = text;
        if (banner != null && banner.activeSelf != has) banner.SetActive(has);
    }
}
