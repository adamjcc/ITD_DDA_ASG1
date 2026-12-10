using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using Debug = UnityEngine.Debug;

/// <summary>
/// Double-checks every DataManager function against the REAL database, from the Editor menu.
///   Tools > BakeLab > Firebase self-test             (reads only)
///   Tools > BakeLab > Firebase self-test + test save (also saves ONE 1-star test bake)
/// Run it in PLAY MODE (Firebase callbacks need the game running). Sign in first (BakeLab_UI)
/// to test the player and save checks; as a guest those are skipped.
/// Results print to the Console as PASS / WARN / FAIL with how long each took.
/// Offline test: turn Wi-Fi off and run it again. Every check must still finish within about 5 s.
/// (Editor-only: it lives in an Editor folder, so it's never built into the APK.)
/// </summary>
public static class FirebaseSelfTest
{
    private static int pass, warn, fail;
    private static Stopwatch clock;

    [MenuItem("Tools/BakeLab/Firebase self-test")]
    private static void RunReadOnly() => Run(save: false);

    [MenuItem("Tools/BakeLab/Firebase self-test + test save")]
    private static void RunWithSave() => Run(save: true);

    private static void Run(bool save)
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("[SelfTest] Press Play first (open BakeLab_UI, sign in if you want the player checks).");
            return;
        }
        pass = warn = fail = 0;
        Debug.Log("[SelfTest] ---- start ----  signed in: " + (DataManager.IsSignedIn ? DataManager.Uid : "no (guest)"));
        TestLeaderboard(() => TestRecipe(() => TestAnnouncement(() => TestPlayer(save, Finish))));
    }

    private static void TestLeaderboard(System.Action next)
    {
        clock = Stopwatch.StartNew();
        DataManager.LoadLeaderboard(10, list =>
        {
            if (list == null) Fail("LoadLeaderboard returned null (should be an empty list)");
            else if (list.Count == 0) Warn("LoadLeaderboard: 0 rows. Not written yet, no data in leaderboard/golden_ball, offline, or rules block reads");
            else
            {
                bool sorted = true, uids = true;
                for (int i = 0; i < list.Count; i++)
                {
                    if (string.IsNullOrEmpty(list[i].uid)) uids = false;
                    if (i > 0 && list[i].score > list[i - 1].score) sorted = false;
                }
                if (!sorted) Fail("LoadLeaderboard: not highest-first (forgot list.Reverse()?)");
                else if (!uids) Fail("LoadLeaderboard: uid missing (set entry.uid = child.Key)");
                else Pass($"LoadLeaderboard: {list.Count} rows, top = {list[0].username} ({list[0].score})");
            }
            next();
        });
    }

    private static void TestRecipe(System.Action next)
    {
        clock = Stopwatch.StartNew();
        DataManager.LoadRecipeJson(json =>
        {
            if (string.IsNullOrEmpty(json)) Warn("LoadRecipeJson: null. Import recipes/golden_ball (spec §2), or you're offline (then the local recipe is used)");
            else
            {
                Recipe r = UnityEngine.JsonUtility.FromJson<Recipe>(json);
                if (r?.steps == null || r.steps.Length != 6) Fail("LoadRecipeJson: recipe doesn't have 6 steps");
                else Pass($"LoadRecipeJson: '{r.name}', 6 steps");
            }
            next();
        });
    }

    private static void TestAnnouncement(System.Action next)
    {
        clock = Stopwatch.StartNew();
        string a = DataManager.CurrentAnnouncement;
        if (string.IsNullOrEmpty(a)) Warn("Announcement is empty. Fine if announcementOn is false; otherwise write ListenForAnnouncement/OnConfigChanged");
        else Pass($"Announcement: \"{a}\"  (change it in the console: it should update here and in-game within a second)");
        next();
    }

    private static void TestPlayer(bool save, System.Action next)
    {
        if (!DataManager.IsSignedIn)
        {
            Warn("Not signed in: skipped LoadPlayer, LoadRecentBakes and SaveBake. Sign in on the login page, then run again");
            next();
            return;
        }

        clock = Stopwatch.StartNew();
        DataManager.LoadPlayer(before =>
        {
            if (before == null) Fail("LoadPlayer: null for a signed-in user. Not written yet, profile missing (sign up again), or offline");
            else Pass($"LoadPlayer: {before.username}, {before.totalBakes} bakes, best {before.bestStars} stars / {before.bestScore}");

            clock = Stopwatch.StartNew();
            DataManager.LoadRecentBakes(3, recent =>
            {
                Pass($"LoadRecentBakes: {recent.Count} recent bake(s)");
                if (!save) { next(); return; }
                TestSave(before, next);
            });
        });
    }

    private static void TestSave(PlayerProfile before, System.Action next)
    {
        // A slow 1-star bake: low score, so it never beats a real best on the leaderboard.
        var test = new BakeResult { stars = 1, timeSec = 599, wrongDrops = 9, score = ScoreCalculator.Score(1, 599) };
        clock = Stopwatch.StartNew();
        DataManager.SaveBake(test, ok =>
        {
            if (!ok) { Fail("SaveBake returned false. Not written yet, rules denied it (see Console warning), or offline"); next(); return; }
            Pass("SaveBake: true");

            clock = Stopwatch.StartNew();
            DataManager.LoadPlayer(after =>
            {
                int expected = (before?.totalBakes ?? 0) + 1;
                if (after == null) Fail("After save: LoadPlayer returned null");
                else if (after.totalBakes != expected) Fail($"After save: totalBakes is {after.totalBakes}, expected {expected}");
                else Pass($"After save: totalBakes went up to {after.totalBakes}");

                DataManager.LoadRecentBakes(1, recent =>
                {
                    if (recent.Count == 1 && recent[0].timeSec == 599) Pass("After save: the test bake is the newest recent bake");
                    else Fail("After save: test bake not found in players/{uid}/recent");
                    next();
                });
            });
        });
    }

    private static void Finish()
    {
        string line = $"[SelfTest] ---- done: {pass} pass, {warn} warn, {fail} fail ----";
        if (fail > 0) Debug.LogError(line); else Debug.Log(line);
    }

    private static string Ms => clock == null ? "" : $" ({clock.ElapsedMilliseconds} ms)";
    private static void Pass(string m) { pass++; Debug.Log("[SelfTest] PASS " + m + Ms); }
    private static void Warn(string m) { warn++; Debug.LogWarning("[SelfTest] WARN " + m + Ms); }
    private static void Fail(string m) { fail++; Debug.LogError("[SelfTest] FAIL " + m + Ms); }
}
