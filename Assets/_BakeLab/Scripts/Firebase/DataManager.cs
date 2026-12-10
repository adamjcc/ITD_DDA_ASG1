using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

/// <summary>
/// EVERY database read and write in the game goes through here. Nothing else touches Firebase Database.
/// (Login/sign-up stay in databaseScript, which calls CreatePlayer.)
///
/// WHY A STATIC CLASS (no GameObject, no DontDestroyOnLoad):
///   Firebase keeps its own connection and the signed-in user for the whole app, in
///   FirebaseDatabase.DefaultInstance and FirebaseAuth.DefaultInstance. So any script in any scene
///   can call DataManager.SaveBake(...) and it just works, in BakeLab_UI or BakeLab_Main.
///
/// THE 3 PROMISES (every method keeps them, so callers stay simple):
///   1. 'done' runs EXACTLY ONCE: success, failure, or after 5 s with no answer (Once helper).
///   2. 'done' runs on Unity's main thread (ContinueWithOnMainThread), so it may touch UI.
///   3. Failure gives false / null / an empty list. Nothing throws.
///
/// DATABASE PATHS (full tree + rules: 2026-12-11-bakelab-firebase-and-web-spec.md §2-§4)
///   players/{uid}                     PlayerProfile         (+ recent/{pushId}: short bake copies)
///   bakes/{pushId}                    BakeResult            (every finished, signed-in bake)
///   leaderboard/golden_ball/{uid}     LeaderboardEntry      (only your BEST score)
///   recipes/golden_ball               the recipe JSON       (Task 10)
///   config                            announcement, announcementOn
///
/// WHO WRITES WHAT HERE
///   Claude (done): Init, IsSignedIn/Uid, Once, CreatePlayer, LoadRecentBakes, LoadRecipeJson
///   YOU (TODO):    LoadPlayer, LoadLeaderboard, SaveBake, ListenForAnnouncement + OnConfigChanged
///   Test them with  Tools > BakeLab > Firebase self-test  in Play mode (see the roadmap).
/// </summary>
public static class DataManager
{
    public const string RecipeId = "golden_ball";
    private const float TimeoutSeconds = 5f;

    /// <summary>Raised whenever the admin changes config. "" means "no announcement".</summary>
    public static event Action<string> AnnouncementChanged;
    /// <summary>The latest announcement ("" if none). Read this first: the late-subscriber fix.</summary>
    public static string CurrentAnnouncement { get; private set; } = "";

    /// <summary>Guest = not signed in. Firebase remembers the user across scenes (and app launches).</summary>
    public static bool IsSignedIn => FirebaseAuth.DefaultInstance.CurrentUser != null;
    public static string Uid => FirebaseAuth.DefaultInstance.CurrentUser?.UserId;

    private static DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;
    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private static bool listeningForConfig;

    // Runs once when the app starts, before the first scene loads. No GameObject needed.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        listeningForConfig = false;
        try
        {
            // Offline cache: reads come from the phone when there's no internet, and writes are
            // queued and sent later. Must be set BEFORE any other database call.
            FirebaseDatabase.DefaultInstance.SetPersistenceEnabled(true);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Firebase offline cache not enabled: " + e.Message);
        }
        ListenForAnnouncement();
    }

    // ------------------------------------------------------------------ helpers (done)

    /// <summary>
    /// Wraps 'done' so it can only run once, and runs it with 'fallback' after 5 s if Firebase
    /// hasn't answered (no internet). Use it at the top of every method:
    ///     var finish = Once(done, null);   ...later...   finish(result);
    /// </summary>
    private static Action<T> Once<T>(Action<T> done, T fallback)
    {
        bool finished = false;
        void Finish(T value)
        {
            if (finished) return;
            finished = true;
            done?.Invoke(value);
        }
        Task.Delay(TimeSpan.FromSeconds(TimeoutSeconds)).ContinueWithOnMainThread(_ => Finish(fallback));
        return Finish;
    }

    private static bool Succeeded(Task task) => !task.IsFaulted && !task.IsCanceled;

    // ------------------------------------------------------------------ players (done)

    /// <summary>Sign-up: create players/{uid} with a fresh profile. Called by databaseScript.</summary>
    public static void CreatePlayer(string username, Action<bool> done = null)
    {
        if (!IsSignedIn)
        {
            done?.Invoke(false);
            return;
        }
        var finish = Once(done, false);

        var profile = new PlayerProfile { username = username, createdAt = Now };
        Root.Child("players").Child(Uid)
            .SetRawJsonValueAsync(JsonUtility.ToJson(profile))
            .ContinueWithOnMainThread(task =>
            {
                if (!Succeeded(task)) Debug.LogWarning("CreatePlayer failed: " + task.Exception);
                finish(Succeeded(task));
            });
    }

    /// <summary>
    /// YOU WRITE (15 min). Read players/{uid} and turn it into a PlayerProfile.
    /// Used by: the Profile page, and SaveBake (to compare with your old bests).
    /// </summary>
    public static void LoadPlayer(Action<PlayerProfile> done)
    {
        // TODO:
        // 1. Guests have no profile:  if (!IsSignedIn) { done?.Invoke(null); return; }
        // 2. var finish = Once(done, null);
        // 3. Root.Child("players").Child(Uid).GetValueAsync().ContinueWithOnMainThread(task =>
        //    {
        //        a. Failed, or nothing there?  if (!Succeeded(task) || !task.Result.Exists) { finish(null); return; }
        //        b. string json = task.Result.GetRawJsonValue();
        //        c. finish(JsonUtility.FromJson<PlayerProfile>(json));
        //    });
        // Same pattern as databaseScript's Login profile load (class lesson), just returned via 'finish'.
        done?.Invoke(null); // placeholder (acts as "offline"): delete once written
    }

    /// <summary>Profile page: your newest bakes from players/{uid}/recent, newest first.</summary>
    public static void LoadRecentBakes(int count, Action<List<BakeResult>> done)
    {
        if (!IsSignedIn) { done?.Invoke(new List<BakeResult>()); return; }
        var finish = Once(done, new List<BakeResult>());

        Root.Child("players").Child(Uid).Child("recent")
            .OrderByChild("completedAt").LimitToLast(count)
            .GetValueAsync().ContinueWithOnMainThread(task =>
            {
                var list = new List<BakeResult>();
                if (Succeeded(task))
                {
                    foreach (DataSnapshot child in task.Result.Children)
                        list.Add(JsonUtility.FromJson<BakeResult>(child.GetRawJsonValue()));
                }
                list.Reverse(); // Firebase gives oldest first
                finish(list);
            });
    }

    // ------------------------------------------------------------------ leaderboard

    /// <summary>
    /// YOU WRITE (20 min). The top 'count' scores, HIGHEST FIRST. Public: guests can read it too.
    /// Used by: the Leaderboard page (podium + rows).
    /// </summary>
    public static void LoadLeaderboard(int count, Action<List<LeaderboardEntry>> done)
    {
        // TODO:
        // 1. var finish = Once(done, new List<LeaderboardEntry>());
        // 2. Build the QUERY (sorted and cut on the server, so only 'count' rows are downloaded):
        //      Root.Child("leaderboard").Child(RecipeId).OrderByChild("score").LimitToLast(count)
        //    LimitToLast because OrderByChild sorts SMALLEST first; the best scores are at the end.
        // 3. .GetValueAsync().ContinueWithOnMainThread(task =>
        //    {
        //        var list = new List<LeaderboardEntry>();
        //        if (Succeeded(task))
        //            foreach (DataSnapshot child in task.Result.Children)       // in score order
        //            {
        //                var entry = JsonUtility.FromJson<LeaderboardEntry>(child.GetRawJsonValue());
        //                entry.uid = child.Key;                                    // the key IS the uid
        //                list.Add(entry);
        //            }
        //        list.Reverse();                                                   // highest first
        //        finish(list);
        //    });
        // Check: rules need  "leaderboard": { "$recipe": { ".indexOn": ["score"] } }  or Firebase warns.
        done?.Invoke(new List<LeaderboardEntry>()); // placeholder (acts as "offline"): delete once written
    }

    // ------------------------------------------------------------------ saving a bake

    /// <summary>
    /// YOU WRITE (40 min, the important one). Save a finished bake in ONE multi-path update:
    /// the bake, the player's totals/bests, a recent copy, and the leaderboard only on a new best.
    /// Caller (ResultsPanel) fills stars, timeSec, wrongDrops, score. You fill the rest.
    /// </summary>
    public static void SaveBake(BakeResult result, Action<bool> done)
    {
        // TODO:
        // 1. Guests never write:  if (!IsSignedIn || result == null) { done?.Invoke(false); return; }
        // 2. var finish = Once(done, false);
        // 3. Load the old profile first (you need the username and the old bests):
        //    LoadPlayer(profile =>
        //    {
        //        if (profile == null) profile = new PlayerProfile { username = "Baker" };  // no profile yet / offline
        //
        //        a. Fill in the rest of the result:
        //           result.uid = Uid;  result.username = profile.username;
        //           result.recipeId = RecipeId;  result.completedAt = Now;
        //
        //        b. One key for the new bake:  string key = Root.Child("bakes").Push().Key;
        //           string me = "players/" + Uid + "/";
        //
        //        c. Every change goes in ONE dictionary. Keys are PATHS from the root:
        //           var updates = new Dictionary<string, object>();
        //           updates["bakes/" + key]          = result.ToDictionary();
        //           updates[me + "recent/" + key]    = result.ToRecentDictionary();
        //           updates[me + "totalBakes"]       = profile.totalBakes + 1;
        //           updates[me + "lastBakeAt"]       = result.completedAt;
        //           if (result.stars > profile.bestStars) updates[me + "bestStars"] = result.stars;
        //           if (profile.bestTimeSec == 0 || result.timeSec < profile.bestTimeSec)
        //               updates[me + "bestTimeSec"] = result.timeSec;
        //
        //        d. Leaderboard ONLY on a new personal best score:
        //           if (result.score > profile.bestScore)
        //           {
        //               updates[me + "bestScore"] = result.score;
        //               updates["leaderboard/" + RecipeId + "/" + Uid] = new LeaderboardEntry {
        //                   username = profile.username,
        //                   bestStars = Mathf.Max(result.stars, profile.bestStars),
        //                   bestTimeSec = (profile.bestTimeSec == 0) ? result.timeSec : Mathf.Min(result.timeSec, profile.bestTimeSec),
        //                   score = result.score }.ToDictionary();
        //           }
        //
        //        e. Root.UpdateChildrenAsync(updates).ContinueWithOnMainThread(task =>
        //           {
        //               if (!Succeeded(task)) Debug.LogWarning("SaveBake failed: " + task.Exception);
        //               finish(Succeeded(task));
        //           });
        //    });
        //
        // WHY ONE UPDATE: all paths change together or none do, so the leaderboard can never
        // show a bake that isn't in bakes/ (atomic). The rules still check every path.
        done?.Invoke(false); // placeholder (acts as "offline"): delete once written
    }

    // ------------------------------------------------------------------ live announcement (Task 10)

    /// <summary>
    /// YOU WRITE (15 min). Start listening to config ONCE (Init calls this at app start).
    /// ValueChanged fires right away with the current value, then again on every change:
    /// this is what makes the admin's announcement appear live in the game.
    /// </summary>
    private static void ListenForAnnouncement()
    {
        if (listeningForConfig) return;
        listeningForConfig = true;
        // TODO: Root.Child("config").ValueChanged += OnConfigChanged;
        // (Never removed: a static class lives as long as the app, so one listener for the whole run.)
    }

    private static void OnConfigChanged(object sender, ValueChangedEventArgs args)
    {
        // TODO:
        // 1. if (args.DatabaseError != null) { Debug.LogWarning(args.DatabaseError.Message); return; }
        // 2. DataSnapshot config = args.Snapshot;
        // 3. bool on = config.Child("announcementOn").Value is bool b && b;
        //    string text = config.Child("announcement").Value as string;
        // 4. CurrentAnnouncement = on && !string.IsNullOrWhiteSpace(text) ? text : "";
        // 5. AnnouncementChanged?.Invoke(CurrentAnnouncement);
        // Unity's Firebase SDK runs ValueChanged on the main thread, so the banner can update straight away.
    }

    // ------------------------------------------------------------------ cloud recipe (Task 10, done)

    /// <summary>Raw JSON of recipes/golden_ball, or null (offline, missing, or 5 s timeout).</summary>
    public static void LoadRecipeJson(Action<string> done)
    {
        var finish = Once(done, null);
        Root.Child("recipes").Child(RecipeId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            bool ok = Succeeded(task) && task.Result.Exists;
            finish(ok ? task.Result.GetRawJsonValue() : null);
        });
    }
}
