using System;
using System.Collections.Generic;

// the shapes of what we save in firebase. field names are the json keys so they have to match the db exactly
// ToDictionary is there cos UpdateChildrenAsync (multi path save) only takes plain values and dictionarys, not a C# object

/// <summary>players/{uid}</summary>
[Serializable]
public class PlayerProfile
{
    public string username;
    public long createdAt;   // epoch ms
    public int totalBakes;
    public int bestStars;
    public int bestTimeSec;   // 0 = no bake yet
    public int bestScore;
    public long lastBakeAt;
}

/// <summary>bakes/{pushId}, plus a short copy in players/{uid}/recent/{pushId}</summary>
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
    public long completedAt;   // epoch ms
    public int helpers;   // how many friends helped (0 = solo)
    public string kitchenCode;   // "" when solo

    public Dictionary<string, object> ToDictionary() => new Dictionary<string, object>
    {
        ["uid"] = uid, ["username"] = username, ["recipeId"] = recipeId,
        ["stars"] = stars, ["timeSec"] = timeSec, ["wrongDrops"] = wrongDrops,
        ["score"] = score, ["completedAt"] = completedAt,
        ["helpers"] = helpers, ["kitchenCode"] = kitchenCode ?? "",
    };

    /// <summary>the short copy kept under the player for the profile pages recent bakes</summary>
    public Dictionary<string, object> ToRecentDictionary() => new Dictionary<string, object>
    {
        ["recipeId"] = recipeId, ["stars"] = stars, ["timeSec"] = timeSec, ["score"] = score, ["completedAt"] = completedAt,
    };
}

/// <summary>leaderboard/{recipeId}/{uid}, your best bake of one recipe. uid isnt stored inside, its the key</summary>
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

/// <summary>
/// vouchers/{uid}/{voucherId}. id says why: first_{recipe} ($5) or stars3_{recipe} ($3), rules only allow each id once
/// redeemedAt stays 0 until its used at the counter (can only be set once)
/// </summary>
[Serializable]
public class Voucher
{
    [NonSerialized] public string id;
    public string title;   // "$5 KELE voucher"
    public int value;   // dollars
    public string code;   // "KELE-7H3Q-9XPM", shown at the counter
    public string recipeId;
    public string reason;   // "For your first batch of pineapple balls"
    public long earnedAt;   // epoch ms
    public long redeemedAt;   // 0 = not used yet

    public bool IsUsed => redeemedAt > 0;

    public Dictionary<string, object> ToDictionary() => new Dictionary<string, object>
    {
        ["title"] = title, ["value"] = value, ["code"] = code, ["recipeId"] = recipeId,
        ["reason"] = reason, ["earnedAt"] = earnedAt,
    };
}
