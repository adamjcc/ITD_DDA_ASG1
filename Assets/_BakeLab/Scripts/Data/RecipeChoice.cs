/// <summary>
/// which recipe the player is baking (golden_ball or open_tart)
/// its static so it survives the scene change from the menu to BakeLab_Main/View without a DontDestroyOnLoad object
/// ids match the db (recipes/{id}, leaderboard/{id}) and the json files in Resources/Data
/// </summary>
public static class RecipeChoice
{
    public const string Balls = "golden_ball";
    public const string Tarts = "open_tart";

    /// <summary>both recipes in menu order, for when we need to check every recipe</summary>
    public static readonly string[] All = { Balls, Tarts };

    /// <summary>recipe being baked or viewed, starts on the balls</summary>
    public static string Current { get; set; } = Balls;

    public static bool IsTarts => Current == Tarts;

    /// <summary>"Golden pineapple balls" / "Open-faced pineapple tarts" for titles</summary>
    public static string NameOf(string recipeId)
    {
        if (recipeId == Tarts)
        {
            return "Open-faced pineapple tarts";
        }
        return "Golden pineapple balls";
    }

    /// <summary>"pineapple balls" / "pineapple tarts" for inside sentences</summary>
    public static string ShortNameOf(string recipeId)
    {
        if (recipeId == Tarts)
        {
            return "pineapple tarts";
        }
        return "pineapple balls";
    }

    /// <summary>just one, "pineapple ball" / "pineapple tart" (AR viewer)</summary>
    public static string OneOf(string recipeId)
    {
        if (recipeId == Tarts)
        {
            return "pineapple tart";
        }
        return "pineapple ball";
    }
}
