using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

/// <summary>
/// all the realtime database reads and writes go thru here (login/signup is in databaseScript)
/// its static so any scene can call it, firebase already keeps the connection + signed in user for the whole app
/// every method calls done once only, on the main thread, and gives false/null/empty list if it fails or times out (5s)
/// paths: players/{uid}, bakes/{id}, leaderboard/{recipeId}/{uid}, recipes/{recipeId}, config, vouchers/{uid}/{id}
/// </summary>
public static class DataManager
{
    /// <summary>the recipe being baked, picked on the menu</summary>
    public static string RecipeId => RecipeChoice.Current;
    private const float TimeoutSeconds = 5f;

    /// <summary>fires when the admin changes the announcement, "" means none</summary>
    public static event Action<string> AnnouncementChanged;
    /// <summary>latest announcement, for scripts that subscribe after it already fired</summary>
    public static string CurrentAnnouncement { get; private set; } = "";

    /// <summary>guest = not signed in</summary>
    public static bool IsSignedIn => FirebaseAuth.DefaultInstance.CurrentUser != null;
    public static string Uid => FirebaseAuth.DefaultInstance.CurrentUser?.UserId;

    // public so KitchenSession can get to kitchens/{code}
    public static DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;
    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private static bool listeningForConfig;

    // runs once when the app starts, before the first scene
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        listeningForConfig = false;
        try
        {
            // offline cache, reads work without internet and writes get sent later. has to be set before any other db call
            FirebaseDatabase.DefaultInstance.SetPersistenceEnabled(true);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Firebase offline cache not enabled: " + e.Message);
        }
        ListenForAnnouncement();
    }

    // ---------- helpers

    /// <summary>
    /// wraps done so it only runs once, and calls it with fallback after 5s if firebase never answers (no internet)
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

    // ---------- players

    /// <summary>signup: makes players/{uid} with a fresh profile</summary>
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

    /// <summary>reads players/{uid}, null for guests or if its missing/offline</summary>
    public static void LoadPlayer(Action<PlayerProfile> done)
    {
        if (!IsSignedIn)
        {
            done?.Invoke(null);
            return;
        }
        var finish = Once(done, null);
        Root.Child("players").Child(Uid)
            .GetValueAsync().ContinueWithOnMainThread(task =>
            {
                if (!Succeeded(task) || !task.Result.Exists)
                {
                    finish(null);
                    return;
                }
                string json = task.Result.GetRawJsonValue();
                finish(JsonUtility.FromJson<PlayerProfile>(json));
            });
    }


    /// <summary>newest bakes from players/{uid}/recent for the profile page, newest first</summary>
    public static void LoadRecentBakes(int count, Action<List<BakeResult>> done)
    {
        if (!IsSignedIn) { done?.Invoke(new List<BakeResult>()); return; }
        var finish = Once(done, new List<BakeResult>());

        // with the offline cache on, a new query can answer from the empty local copy before the server does
        // KeepSynced makes it keep this players data fresh so that doesnt happen
        Root.Child("players").Child(Uid).KeepSynced(true);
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
                list.Reverse();   // firebase gives oldest first
                finish(list);
            });
    }

    // ---------- leaderboard

    /// <summary>top scores for the current recipe, highest first. guests can read it too</summary>
    public static void LoadLeaderboard(int count, Action<List<LeaderboardEntry>> done)
    {
        var finish = Once(done, new List<LeaderboardEntry>());

        // sorted and cut on the server so we only download count rows
        // OrderByChild sorts smallest first so the best ones are at the end
        Root.Child("leaderboard").Child(RecipeId)
            .OrderByChild("score").LimitToLast(count)
            .GetValueAsync().ContinueWithOnMainThread(task =>
            {
                var list = new List<LeaderboardEntry>();
                if (Succeeded(task))
                {
                    foreach (DataSnapshot child in task.Result.Children)   // in score order
                    {
                        var entry = JsonUtility.FromJson<LeaderboardEntry>(child.GetRawJsonValue());
                        entry.uid = child.Key;   // key is the uid
                        list.Add(entry);
                    }
                }
                else
                {
                    Debug.LogWarning("LoadLeaderboard failed: " + task.Exception);
                }
                list.Reverse();   // highest first
                finish(list);
            });
    }

    /// <summary>
    /// your own leaderboard row (your best) for one recipe, or null if you havent baked it yet / guest / offline
    /// each recipe has its own best so the new best check uses this instead of the profiles bestScore
    /// </summary>
    public static void LoadMyBest(string recipeId, Action<LeaderboardEntry> done)
    {
        if (!IsSignedIn)
        {
            done?.Invoke(null);
            return;
        }
        var finish = Once(done, null);
        Root.Child("leaderboard").Child(recipeId).Child(Uid)
            .GetValueAsync().ContinueWithOnMainThread(task =>
            {
                if (!Succeeded(task) || !task.Result.Exists)
                {
                    finish(null);
                    return;
                }
                finish(JsonUtility.FromJson<LeaderboardEntry>(task.Result.GetRawJsonValue()));
            });
    }

    // ---------- saving a bake

    /// <summary>
    /// saves a finished bake in one multi path update: the bake, profile totals/bests, a recent copy, and the leaderboard row if its a new best
    /// ResultsPanel fills stars, timeSec, wrongDrops and score, this fills the rest
    /// </summary>
    public static void SaveBake(BakeResult result, Action<bool> done)
    {
        if (!IsSignedIn || result == null)
        {
            done?.Invoke(false);
            return;
        }
        var finish = Once(done, false);
        string uid = Uid;   // keep it, player could sign out while we wait
        string recipeId = RecipeId;   // same for the recipe

        // load the old profile and your old best for this recipe first, need the username, old totals and if this beats your best
        LoadPlayer(profile => LoadMyBest(recipeId, best =>
        {
            bool knownProfile = profile != null;   // vouchers need the real before numbers
            if (profile == null) profile = new PlayerProfile { username = "Baker" };   // no profile yet or offline

            result.uid = uid;
            result.username = string.IsNullOrEmpty(profile.username) ? "Baker" : profile.username;
            result.recipeId = recipeId;
            result.completedAt = Now;

            string key = Root.Child("bakes").Push().Key;   // one new id used in 2 places
            string me = "players/" + uid + "/";

            // every change goes in one dictionary, keys are paths from the root
            var updates = new Dictionary<string, object>
            {
                ["bakes/" + key] = result.ToDictionary(),
                [me + "recent/" + key] = result.ToRecentDictionary(),
                [me + "totalBakes"] = profile.totalBakes + 1,
                [me + "lastBakeAt"] = result.completedAt,
            };
            // profile bests are for all recipes together (profile page shows them)
            if (result.stars > profile.bestStars) updates[me + "bestStars"] = result.stars;
            if (profile.bestTimeSec == 0 || result.timeSec < profile.bestTimeSec) updates[me + "bestTimeSec"] = result.timeSec;
            if (result.score > profile.bestScore) updates[me + "bestScore"] = result.score;

            // each recipe has its own leaderboard, your row only changes on a new best
            if (best == null || result.score > best.score)
            {
                int bestStars = result.stars;
                int bestTime = result.timeSec;
                if (best != null)
                {
                    bestStars = Mathf.Max(bestStars, best.bestStars);
                    bestTime = Mathf.Min(bestTime, best.bestTimeSec);
                }

                updates["leaderboard/" + recipeId + "/" + uid] = new LeaderboardEntry
                {
                    username = result.username,
                    bestStars = bestStars,
                    bestTimeSec = bestTime,
                    score = result.score,
                }.ToDictionary();
            }

            // one update means all paths change together or none do, so the leaderboard cant show a bake thats not in bakes/
            Root.UpdateChildrenAsync(updates).ContinueWithOnMainThread(task =>
            {
                if (!Succeeded(task)) Debug.LogWarning("SaveBake failed: " + task.Exception);
                finish(Succeeded(task));
                if (Succeeded(task) && knownProfile) AwardVouchers(uid, best, result);
            });
        }));
    }

    // ---------- KELE vouchers

    /// <summary>fires each time a new voucher is saved, ResultsPanel shows it</summary>
    public static event Action<Voucher> VoucherEarned;

    // voucher code letters, no 0/O or 1/I/L so its easy to read out at the counter
    private const string CodeLetters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    /// <summary>
    /// after a bake saves: $5 the first time you finish a recipe, $3 the first time you get 3 stars on it
    /// best is your row from before this bake (null = first time). each voucher is its own write after the bake saved,
    /// so a voucher problem cant stop the bake saving. rules dont allow a 2nd copy of the same id
    /// </summary>
    private static void AwardVouchers(string uid, LeaderboardEntry best, BakeResult result)
    {
        if (best == null)
        {
            GiveFirstVoucher(uid, result.recipeId);
        }
        if (result.stars == 3 && (best == null || best.bestStars < 3))
        {
            GiveStarsVoucher(uid, result.recipeId);
        }
    }

    // the 2 vouchers each recipe can give, ids like first_open_tart or stars3_golden_ball
    private static void GiveFirstVoucher(string uid, string recipeId, Action<bool> done = null)
    {
        string reason = "For your first batch of " + RecipeChoice.ShortNameOf(recipeId);
        GiveVoucher(uid, "first_" + recipeId, 5, reason, recipeId, done);
    }

    private static void GiveStarsVoucher(string uid, string recipeId, Action<bool> done = null)
    {
        string reason = "For 3 stars on your " + RecipeChoice.ShortNameOf(recipeId);
        GiveVoucher(uid, "stars3_" + recipeId, 3, reason, recipeId, done);
    }

    private static void GiveVoucher(string uid, string id, int value, string reason, string recipeId, Action<bool> done = null)
    {
        var finish = Once(done, false);
        var voucher = new Voucher
        {
            id = id, title = "$" + value + " KELE voucher", value = value, code = NewVoucherCode(),
            recipeId = recipeId, reason = reason, earnedAt = Now,
        };
        Root.Child("vouchers").Child(uid).Child(id).SetValueAsync(voucher.ToDictionary())
            .ContinueWithOnMainThread(task =>
            {
                if (Succeeded(task)) VoucherEarned?.Invoke(voucher);
                else Debug.Log("Voucher " + id + " not added (already earned, or offline): " + task.Exception?.GetBaseException().Message);
                finish(Succeeded(task));
            });
    }

    /// <summary>
    /// vouchers page uses this instead of LoadVouchers. it also gives any voucher you shouldve got already
    /// (bakes from before vouchers existed, or a write that failed offline). having a leaderboard row = you finished that recipe
    /// </summary>
    public static void CatchUpVouchers(Action<List<Voucher>> done)
    {
        LoadVouchers(vouchers =>
        {
            bool Has(string id) => vouchers.Exists(v => v.id == id);
            int recipesLeft = RecipeChoice.All.Length;   // recipe checks still waiting
            int giving = 0;   // voucher writes still waiting
            bool gaveAny = false;

            // called after every check and write, only the last one actually finishes
            void Finished()
            {
                if (recipesLeft > 0 || giving > 0) return;
                if (gaveAny) LoadVouchers(done);   // read again so the new ones show up
                else done?.Invoke(vouchers);
            }

            void Give(Action<string, string, Action<bool>> giveVoucher, string recipeId)
            {
                giving++;
                gaveAny = true;
                giveVoucher(Uid, recipeId, _ =>
                {
                    giving--;
                    Finished();
                });
            }

            foreach (string recipeId in RecipeChoice.All)
            {
                LoadMyBest(recipeId, best =>
                {
                    recipesLeft--;
                    if (best != null && !Has("first_" + recipeId))
                    {
                        Give(GiveFirstVoucher, recipeId);
                    }
                    if (best != null && best.bestStars >= 3 && !Has("stars3_" + recipeId))
                    {
                        Give(GiveStarsVoucher, recipeId);
                    }
                    Finished();
                });
            }
        });
    }

    private static string NewVoucherCode()
    {
        var random = new System.Random();
        char Pick() => CodeLetters[random.Next(CodeLetters.Length)];
        return "KELE-" + Pick() + Pick() + Pick() + Pick() + "-" + Pick() + Pick() + Pick() + Pick();
    }

    /// <summary>your vouchers newest first (empty for guests/offline)</summary>
    public static void LoadVouchers(Action<List<Voucher>> done)
    {
        if (!IsSignedIn)
        {
            done?.Invoke(new List<Voucher>());
            return;
        }
        var finish = Once(done, new List<Voucher>());
        Root.Child("vouchers").Child(Uid).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            var vouchers = new List<Voucher>();
            if (Succeeded(task))
            {
                foreach (DataSnapshot child in task.Result.Children)
                {
                    Voucher voucher = JsonUtility.FromJson<Voucher>(child.GetRawJsonValue());
                    if (voucher == null) continue;
                    voucher.id = child.Key;
                    vouchers.Add(voucher);
                }
            }
            vouchers.Sort((a, b) => b.earnedAt.CompareTo(a.earnedAt));
            finish(vouchers);
        });
    }

    /// <summary>
    /// redeem at the counter, sets redeemedAt. rules only let the owner set it once so it cant be reset from the phone
    /// </summary>
    public static void RedeemVoucher(string voucherId, Action<bool> done)
    {
        if (!IsSignedIn || string.IsNullOrEmpty(voucherId))
        {
            done?.Invoke(false);
            return;
        }
        var finish = Once(done, false);
        Root.Child("vouchers").Child(Uid).Child(voucherId).Child("redeemedAt").SetValueAsync(Now)
            .ContinueWithOnMainThread(task =>
            {
                if (!Succeeded(task)) Debug.LogWarning("RedeemVoucher failed: " + task.Exception);
                finish(Succeeded(task));
            });
    }

    // ---------- live announcement

    /// <summary>
    /// starts listening to config once. ValueChanged fires straight away with the current value then on every change,
    /// thats how the admins announcement shows up live in the game
    /// </summary>
    private static void ListenForAnnouncement()
    {
        if (listeningForConfig) return;
        listeningForConfig = true;
        // never removed, static class lives as long as the app so one listener is enough
        Root.Child("config").ValueChanged += OnConfigChanged;
    }

    private static void OnConfigChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogWarning("Announcement listener: " + args.DatabaseError.Message);
            return;
        }

        DataSnapshot config = args.Snapshot;
        bool on = config.Child("announcementOn").Value is bool b && b;
        string text = config.Child("announcement").Value as string;
        CurrentAnnouncement = on && !string.IsNullOrWhiteSpace(text) ? text : "";

        // firebase raises ValueChanged on the main thread so its ok to touch UI
        AnnouncementChanged?.Invoke(CurrentAnnouncement);
    }

    // ---------- cloud recipe

    /// <summary>raw json of recipes/{RecipeId}, or null if offline/missing/timeout</summary>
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
