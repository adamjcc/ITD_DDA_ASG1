using TMPro;
using UnityEngine;

/// <summary>
/// Main menu greeting: "Good to see you, amy" when signed in, "Good to see you, guest baker" otherwise.
///
/// WHERE: on BakeLab_UI › MainMenuPage. It finds its own PlayerName text, so nothing to drag in.
/// OnEnable runs every time the page is shown, so the name is right after signing in or out.
/// </summary>
public class MainMenuPage : MonoBehaviour
{
    private TMP_Text playerName;

    private void Awake()
    {
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.name == "PlayerName") playerName = text;
        }
    }

    private void OnEnable()
    {
        if (playerName == null) return;

        if (!DataManager.IsSignedIn)
        {
            playerName.text = "guest baker";
            return;
        }

        playerName.text = "Baker";   // shown for the split second before the cloud answers
        DataManager.LoadPlayer(profile =>
        {
            if (this == null || playerName == null) return;   // page closed while we waited
            if (profile != null && !string.IsNullOrEmpty(profile.username)) playerName.text = profile.username;
        });
    }
}
