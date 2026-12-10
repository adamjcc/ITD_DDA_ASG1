using UnityEngine;

/// <summary>
/// TASK 8: turns a finished bake into stars and a score.
///
/// WHY "static class": it has no state and no Inspector settings; it's just maths.
/// No GameObject is needed. Call it from anywhere: ScoreCalculator.Stars(...).
///
/// FUNCTIONS
///   Stars : start at 3 and take 1 off for each problem. Never below 1 (everyone who finishes gets a star).
///   Score : stars matter most (x1000); a faster time adds a small bonus. Used by the leaderboard.
///
/// TEST IT before Results exists: call it from a [ContextMenu] or Debug.Log in any Start:
///   Stars(200, 0, 1f) -> 3      Stars(400, 3, 0.2f) -> 1      Score(3, 200) -> 3400
/// </summary>
public static class ScoreCalculator
{
    /// <param name="seconds">RecipeController.ElapsedSeconds</param>
    /// <param name="wrongDrops">RecipeController.WrongDrops</param>
    /// <param name="bakeQuality">RecipeController.BakeQuality (0..1, from the oven in Task 9)</param>
    public static int Stars(float seconds, int wrongDrops, float bakeQuality)
    {
        int stars = 3;
        if (seconds > 360f) stars--;   // slower than 6 minutes
        if (wrongDrops > 2) stars--;   // more than 2 mistakes
        if (bakeQuality < 0.5f) stars--;   // took the tray out too early or too late
        return Mathf.Max(1, stars);         // the "never below 1" rule
    }

    public static int Score(int stars, float seconds)
    {
        return stars * 1000 + Mathf.Max(0, 600 - Mathf.RoundToInt(seconds));
    }
}
