using UnityEngine;

/// <summary>
/// turns a finished bake into stars and a score, static cos its just maths
/// stars: start at 3, -1 for each problem, never below 1. score: stars x1000 + a small bonus for being fast
/// eg Stars(200, 0, 1) = 3, Stars(400, 3, 0.2) = 1, Score(3, 200) = 3400
/// </summary>
public static class ScoreCalculator
{
    /// <param name="seconds">RecipeController.ElapsedSeconds</param>
    /// <param name="wrongDrops">RecipeController.WrongDrops</param>
    /// <param name="bakeQuality">0..1 from the oven</param>
    public static int Stars(float seconds, int wrongDrops, float bakeQuality)
    {
        int stars = 3;
        if (seconds > 360f) stars--;   // slower than 6 mins
        if (wrongDrops > 2) stars--;   // more than 2 mistakes
        if (bakeQuality < 0.5f) stars--;   // took the tray out too early/late
        return Mathf.Max(1, stars);   // never below 1
    }

    public static int Score(int stars, float seconds)
    {
        return stars * 1000 + Mathf.Max(0, 600 - Mathf.RoundToInt(seconds));
    }
}
