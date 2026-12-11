using System;
using UnityEngine;

/// <summary>
/// The recipe book's content (Resources/Data/recipe_book.json) and which recipes are unlocked.
///
/// A recipe unlocks the first time you finish baking it. That is saved on this phone
/// (PlayerPrefs, so guests unlock too). Signed-in players with bakes saved in Firebase also
/// get it unlocked when they open the book (RecipeBookPage checks their totalBakes).
/// </summary>
public static class RecipeBook
{
    private const string KeyPrefix = "recipeDone_";

    public static bool IsUnlocked(string recipeId) =>
        !string.IsNullOrEmpty(recipeId) && PlayerPrefs.GetInt(KeyPrefix + recipeId, 0) == 1;

    /// <summary>Marks the recipe as finished. Returns true only the first time (to show "new!").</summary>
    public static bool MarkCompleted(string recipeId)
    {
        if (string.IsNullOrEmpty(recipeId) || IsUnlocked(recipeId)) return false;
        PlayerPrefs.SetInt(KeyPrefix + recipeId, 1);
        PlayerPrefs.Save();
        return true;
    }

    /// <summary>The book's pages, read from the JSON in Resources (null if it's missing).</summary>
    public static BookData Load()
    {
        TextAsset asset = Resources.Load<TextAsset>("Data/recipe_book");
        return asset != null ? JsonUtility.FromJson<BookData>(asset.text) : null;
    }

    // ---------- the JSON's shape (JsonUtility needs [Serializable] classes with public fields)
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
        public string subtitle;      // shown on the card once unlocked
        public string lockedHint;    // shown on the card while locked
        public bool available;       // false = not in the game yet ("coming soon")
        public BookSection[] sections;
    }

    [Serializable]
    public class BookSection
    {
        public string heading;
        public string body;
    }
}
