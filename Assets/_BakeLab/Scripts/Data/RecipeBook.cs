using System;
using UnityEngine;

/// <summary>
/// the recipe book content (Resources/Data/recipe_book.json) and which recipes are unlocked
/// a recipe unlocks the first time you finish baking it, saved in PlayerPrefs per account
/// signed in players also get it unlocked from their leaderboard rows (bakes on another phone)
/// </summary>
public static class RecipeBook
{
    private const string KeyPrefix = "recipeDone_";

    // saved per account (or "guest"), so a new account on the same phone starts with everything locked
    private static string Key(string recipeId) => KeyPrefix + (DataManager.Uid ?? "guest") + "_" + recipeId;

    public static bool IsUnlocked(string recipeId) =>
        !string.IsNullOrEmpty(recipeId) && PlayerPrefs.GetInt(Key(recipeId), 0) == 1;

    /// <summary>marks the recipe as done, true only the first time (so we can toast it)</summary>
    public static bool MarkCompleted(string recipeId)
    {
        if (string.IsNullOrEmpty(recipeId) || IsUnlocked(recipeId)) return false;
        PlayerPrefs.SetInt(Key(recipeId), 1);
        PlayerPrefs.Save();
        return true;
    }

    /// <summary>the books pages from the json in Resources, null if missing</summary>
    public static BookData Load()
    {
        TextAsset asset = Resources.Load<TextAsset>("Data/recipe_book");
        return asset != null ? JsonUtility.FromJson<BookData>(asset.text) : null;
    }

    /// <summary>one page on its own, eg the menus recipe card</summary>
    public static BookEntry LoadEntry(string resourcePath)
    {
        TextAsset asset = Resources.Load<TextAsset>(resourcePath);
        return asset != null ? JsonUtility.FromJson<BookEntry>(asset.text) : null;
    }

    /// <summary>
    /// turns the sections into one rich text string for a TMP label (bigger coloured headings), used by the book and the recipe page
    /// </summary>
    public static string Compose(BookSection[] sections, Color headingColor)
    {
        if (sections == null) return "";
        string heading = ColorUtility.ToHtmlStringRGB(headingColor);
        var text = new System.Text.StringBuilder();
        foreach (BookSection section in sections)
        {
            text.Append($"<size=120%><color=#{heading}><b>{section.heading}</b></color></size>\n");
            text.Append(section.body).Append("\n\n");
        }
        return text.ToString().TrimEnd();
    }

    // ---------- json shape (JsonUtility needs [Serializable] classes with public fields)
    [Serializable]
    public class BookData
    {
        public BookEntry[] entries;
    }

    [Serializable]
    public class BookEntry
    {
        public string id;
        public string name;
        public string subtitle;   // shown on the card once unlocked
        public string lockedHint;   // shown on the card while locked
        public bool available;   // false = not in the game yet (coming soon)
        public BookSection[] sections;
    }

    [Serializable]
    public class BookSection
    {
        public string heading;
        public string body;
    }
}
