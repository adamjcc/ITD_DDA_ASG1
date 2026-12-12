using TMPro;
using UnityEngine;

/// <summary>
/// menu greeting, "Good to see you, amy" when signed in or guest baker otherwise. runs every time the page shows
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

        playerName.text = "Baker";   // shown for a split second before firebase answers
        DataManager.LoadPlayer(profile =>
        {
            if (this == null || playerName == null) return;   // page closed while we waited
            if (profile != null && !string.IsNullOrEmpty(profile.username)) playerName.text = profile.username;
        });
    }
}
