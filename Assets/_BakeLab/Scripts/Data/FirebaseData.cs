using System;
using System.Collections.Generic;

// The shapes of what we store in Firebase. Field names = JSON keys, so they must match the
// database exactly (camelCase). JsonUtility reads and writes PUBLIC fields only.
//
// ToDictionary(): UpdateChildrenAsync (one save that changes several paths at once) can't take
// a C# object, only plain values and Dictionary<string, object>. So each class can turn itself
// into a dictionary.

/// <summary>players/{uid}</summary>
[Serializable]
public class PlayerProfile
{
    public string username;
    public long createdAt;      // epoch milliseconds
    public int totalBakes;
    public int bestStars;
    public int bestTimeSec;     // 0 = no bake yet
    public int bestScore;
    public long lastBakeAt;
}

/// <summary>bakes/{pushId}, and a short copy in players/{uid}/recent/{pushId}</summary>
[Serializable]
public class BakeResult
{
    public string uid;
    public string username;
    public string recipeId;
    public int stars;
    public int timeSec;
    public int wrongDrops;
    public int score;
    public long completedAt;    // epoch milliseconds
    public int helpers;         // live kitchen: how many friends helped (0 = solo)
    public string kitchenCode;  // live kitchen code, "" when solo

    public Dictionary<string, object> ToDictionary() => new Dictionary<string, object>
    {
        ["uid"] = uid, ["username"] = username, ["recipeId"] = recipeId,
        ["stars"] = stars, ["timeSec"] = timeSec, ["wrongDrops"] = wrongDrops,
        ["score"] = score, ["completedAt"] = completedAt,
        ["helpers"] = helpers, ["kitchenCode"] = kitchenCode ?? "",
    };

    /// <summary>The short copy kept under the player, for the Profile page's "Recent bakes".</summary>
    public Dictionary<string, object> ToRecentDictionary() => new Dictionary<string, object>
    {
        ["stars"] = stars, ["timeSec"] = timeSec, ["score"] = score, ["completedAt"] = completedAt,
    };
}

/// <summary>leaderboard/golden_ball/{uid}. 'uid' isn't stored inside; it's the key, filled in when loading.</summary>
[Serializable]
public class LeaderboardEntry
{
    [NonSerialized] public string uid;
    public string username;
    public int bestStars;
    public int bestTimeSec;
    public int score;

    public Dictionary<string, object> ToDictionary() => new Dictionary<string, object>
    {
        ["username"] = username, ["bestStars"] = bestStars, ["bestTimeSec"] = bestTimeSec, ["score"] = score,
    };
}
