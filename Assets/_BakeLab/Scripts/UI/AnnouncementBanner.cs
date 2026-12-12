using TMPro;
using UnityEngine;

/// <summary>
/// shows the admins live message (config/announcement) in a little banner, updates within a second
/// the announcement might have come in while we were still on the menu, before this subscribed,
/// so show whats already there first and then subscribe for changes
/// </summary>
public class AnnouncementBanner : MonoBehaviour
{
    [SerializeField] private GameObject banner;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        ShowAnnouncement(DataManager.CurrentAnnouncement);   // whats already there
        DataManager.AnnouncementChanged += ShowAnnouncement;   // then every change
    }

    private void OnDisable()
    {
        DataManager.AnnouncementChanged -= ShowAnnouncement;
    }

    // empty = hide the banner, otherwise set the text and show it
    private void ShowAnnouncement(string text)
    {
        bool has = !string.IsNullOrWhiteSpace(text);
        if (has && label != null) label.text = text;
        if (banner != null && banner.activeSelf != has) banner.SetActive(has);
    }
}
