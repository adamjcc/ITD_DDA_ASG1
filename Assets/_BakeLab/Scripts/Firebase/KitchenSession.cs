using System;
using System.Collections.Generic;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

/// <summary>
/// the live kitchen (host side). while a signed in player bakes this keeps kitchens/{CODE} up to date,
/// friends type the code on pantry.html and their phones update live (eg "the chef needs butter")
/// it doesnt poll anything, it just listens to the game events and copies the new info into the db
/// made when step 0 starts, deleted when the scene closes. if the app dies firebase deletes it (OnDisconnect)
/// guests cant host cos the rules need a signed in host
/// </summary>
public class KitchenSession : MonoBehaviour
{
    public static KitchenSession Instance { get; private set; }

    /// <summary>fires when the code or helper count changes, the HUD pill listens</summary>
    public static event Action Changed;

    public string Code { get; private set; }   // null until the kitchen exists
    public int HelperCount { get; private set; }

    /// <summary>everyone who joined this bake in join order, for the thank you on the results card</summary>
    public IReadOnlyList<string> HelperNames => helperNames;
    private readonly List<string> helperNames = new();
    private readonly HashSet<string> seenHelpers = new();   // helper keys we already said hi to

    // letters that cant be mixed up (no I L O 0 1), same as the website and rules
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private const int MaxTries = 5;

    private DatabaseReference kitchenRef;
    private DatabaseReference helpersRef;
    private bool creating;

    // what we remember about the bake so each write sends a full little map
    private readonly HashSet<string> addedThisStep = new();
    private readonly Dictionary<string, int> used = new();   // ingredient -> times added (egg gets to 2)
    private readonly HashSet<string> inView = new();   // markers the camera can see right now

    // ---------- setup

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        RecipeController.StepStarted += OnStepStarted;
        RecipeController.IngredientAdded += OnIngredientAdded;
        RecipeController.ActionRequested += OnActionRequested;
        RecipeController.BakeFinished += OnBakeFinished;
        IngredientTracker.IngredientAppeared += OnAppeared;
        IngredientTracker.IngredientLost += OnLost;
    }

    private void OnDisable()
    {
        RecipeController.StepStarted -= OnStepStarted;
        RecipeController.IngredientAdded -= OnIngredientAdded;
        RecipeController.ActionRequested -= OnActionRequested;
        RecipeController.BakeFinished -= OnBakeFinished;
        IngredientTracker.IngredientAppeared -= OnAppeared;
        IngredientTracker.IngredientLost -= OnLost;
    }

    // leaving the scene, close the kitchen properly
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (helpersRef != null) helpersRef.ValueChanged -= OnHelpersChanged;   // stop listening
        if (kitchenRef != null)
        {
            kitchenRef.OnDisconnect().Cancel();   // we delete it ourselves now
            kitchenRef.RemoveValueAsync();   // helpers pages show "the kitchen has closed"
        }
    }

    // ---------- game events -> database

    private void OnStepStarted(int index, RecipeStep step)
    {
        addedThisStep.Clear();
        if (index == 0)
        {
            used.Clear();
            if (Code == null) { CreateKitchen(); return; }   // first time, make the kitchen
        }
        Push(StepFields());
    }

    private void OnIngredientAdded(string id)
    {
        addedThisStep.Add(id);
        used[id] = used.TryGetValue(id, out int n) ? n + 1 : 1;
        Push(new Dictionary<string, object>
        {
            ["needed"] = NeededMap(),
            ["added"] = SetToMap(addedThisStep),
            ["used"] = UsedMap(),
        });
    }

    // all ingredients in, chef is stirring or baking now
    private void OnActionRequested(string action)
    {
        Push(new Dictionary<string, object> { ["waitingFor"] = action, ["needed"] = null });
    }

    private void OnAppeared(IngredientView view)
    {
        if (view == null || view.Definition == null) return;
        if (inView.Add(view.Definition.id)) Push(new Dictionary<string, object> { ["inView"] = SetToMap(inView) });
    }

    private void OnLost(IngredientView view)
    {
        if (view == null || view.Definition == null) return;
        if (inView.Remove(view.Definition.id)) Push(new Dictionary<string, object> { ["inView"] = SetToMap(inView) });
    }

    private void OnBakeFinished()
    {
        RecipeController rc = RecipeController.Instance;
        if (rc == null) return;
        int stars = ScoreCalculator.Stars(rc.ElapsedSeconds, rc.WrongDrops, rc.BakeQuality);
        Push(new Dictionary<string, object>
        {
            ["status"] = "finished",
            ["waitingFor"] = "",
            ["needed"] = null,
            ["result"] = new Dictionary<string, object>
            {
                ["stars"] = stars,
                ["timeSec"] = Mathf.RoundToInt(rc.ElapsedSeconds),
                ["score"] = ScoreCalculator.Score(stars, rc.ElapsedSeconds),
            },
        });
    }

    // ---------- creating the kitchen

    private void CreateKitchen()
    {
        if (!DataManager.IsSignedIn || creating) return;   // guests play solo
        creating = true;
        // need the chefs name for the helpers screen
        DataManager.LoadPlayer(profile =>
        {
            if (this == null) return;   // scene closed while we waited
            string name = profile != null && !string.IsNullOrEmpty(profile.username) ? profile.username : "Baker";
            TryCode(name, 1);
        });
    }

    // pick a random code, check its free, then claim it. up to 5 tries
    private void TryCode(string hostName, int attempt)
    {
        if (attempt > MaxTries)
        {
            creating = false;
            Debug.LogWarning("Kitchen: couldn't find a free code. Playing solo.");
            return;
        }

        string code = RandomCode();
        DatabaseReference candidate = DataManager.Root.Child("kitchens").Child(code);

        candidate.GetValueAsync().ContinueWithOnMainThread(check =>
        {
            if (this == null) return;
            if (check.IsFaulted || check.IsCanceled) { creating = false; Debug.LogWarning("Kitchen: offline, playing solo."); return; }
            if (check.Result.Exists) { TryCode(hostName, attempt + 1); return; }   // taken, try another

            candidate.UpdateChildrenAsync(FullKitchen(hostName)).ContinueWithOnMainThread(write =>
            {
                if (this == null) return;
                // rules refuse it if someone grabbed the code just before us, so try again
                if (write.IsFaulted || write.IsCanceled) { TryCode(hostName, attempt + 1); return; }
                OnKitchenCreated(code, candidate);
            });
        });
    }

    private void OnKitchenCreated(string code, DatabaseReference reference)
    {
        creating = false;
        Code = code;
        kitchenRef = reference;

        // if the app dies or loses internet the server deletes the kitchen
        kitchenRef.OnDisconnect().RemoveValue();

        // count helpers live, runs now and every time a helper joins/swipes/leaves
        helpersRef = kitchenRef.Child("helpers");
        helpersRef.ValueChanged += OnHelpersChanged;

        Toast.Show("Kitchen " + code + " is open! Friends can join on the website.");
        Changed?.Invoke();
    }

    private void OnHelpersChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null) return;
        HelperCount = args.Snapshot != null ? (int)args.Snapshot.ChildrenCount : 0;

        // say hi to anyone new. a helper who leaves and comes back has the same key so they only get greeted once
        if (args.Snapshot != null)
        {
            foreach (DataSnapshot helper in args.Snapshot.Children)
            {
                if (!seenHelpers.Add(helper.Key)) continue;
                string name = helper.Child("name").Value as string;
                name = string.IsNullOrWhiteSpace(name) ? "A friend" : name.Trim();
                helperNames.Add(name);
                // noparse so a name like "<b>" shows as typed and doesnt turn into rich text
                Toast.Show("<noparse>" + name + "</noparse> joined your kitchen!");
                AudioManager.Play("chime");
            }
        }
        Changed?.Invoke();
    }

    // ---------- building the data

    // the whole kitchen, written once when its made
    private Dictionary<string, object> FullKitchen(string hostName)
    {
        var data = StepFields();
        data["hostUid"] = DataManager.Uid;   // rules check this is really us
        data["hostName"] = hostName;
        data["recipeId"] = DataManager.RecipeId;
        data["status"] = "baking";
        data["used"] = UsedMap();
        data["inView"] = SetToMap(inView);
        data["createdAt"] = ServerValue.Timestamp;   // server fills in its own time
        data["updatedAt"] = ServerValue.Timestamp;
        return data;
    }

    // everything about the current step
    private Dictionary<string, object> StepFields()
    {
        RecipeController rc = RecipeController.Instance;
        RecipeStep step = rc != null ? rc.CurrentStep : null;
        return new Dictionary<string, object>
        {
            ["step"] = rc != null ? rc.StepIndex : 0,
            ["totalSteps"] = rc != null && rc.CurrentRecipe != null ? rc.CurrentRecipe.steps.Length : 6,
            ["stepTitle"] = step != null ? step.title : "",
            ["action"] = step != null && !string.IsNullOrEmpty(step.action) ? step.action : "add",
            ["waitingFor"] = "",
            ["needed"] = NeededMap(),
            ["added"] = SetToMap(addedThisStep),
        };
    }

    // ingredients this step still needs as { "butter": true }, null = nothing
    private Dictionary<string, object> NeededMap()
    {
        RecipeStep step = RecipeController.Instance != null ? RecipeController.Instance.CurrentStep : null;
        if (step == null || step.ingredients == null) return null;
        var map = new Dictionary<string, object>();
        foreach (string id in step.ingredients)
        {
            if (!addedThisStep.Contains(id)) map[id] = true;
        }
        return map.Count > 0 ? map : null;
    }

    private Dictionary<string, object> UsedMap()
    {
        var map = new Dictionary<string, object>();
        foreach (var pair in used) map[pair.Key] = pair.Value;
        return map.Count > 0 ? map : null;
    }

    // firebase has no set type so a set is saved as { "id": true }, empty = null (deletes it)
    private static Dictionary<string, object> SetToMap(HashSet<string> set)
    {
        if (set.Count == 0) return null;
        var map = new Dictionary<string, object>();
        foreach (string id in set) map[id] = true;
        return map;
    }

    // the one place that writes to the kitchen, adds the time and only updates the given fields
    private void Push(Dictionary<string, object> changes)
    {
        if (kitchenRef == null) return;   // no kitchen (guest, offline, or not made yet)
        changes["updatedAt"] = ServerValue.Timestamp;
        kitchenRef.UpdateChildrenAsync(changes);   // fire and forget, firebase queues it if offline
    }

    private static string RandomCode()
    {
        var chars = new char[4];
        for (int i = 0; i < 4; i++) chars[i] = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        return new string(chars);
    }
}
