using System;
using System.Collections.Generic;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

/// <summary>
/// THE LIVE KITCHEN (host side). While a signed-in player bakes, this keeps one small record in
/// Firebase, kitchens/{CODE}, up to date. Friends open pantry.html, type the code, and their
/// phones react live ("the chef needs butter!"). Each friend's page adds itself under
/// kitchens/{CODE}/helpers, and we count those to show "2 helpers" on the HUD.
///
/// WHERE: on the GameHUD prefab root (so it exists only in BakeLab_Main, for one bake).
/// The HUD pill (SafeArea/KitchenPill) shows the code; KitchenPill.cs listens to 'Changed'.
///
/// THE BIG IDEA: this script never asks "what's happening?". The game already ANNOUNCES things
/// with events (step started, ingredient added, card seen...). We listen to those events and
/// copy the new facts into the database. Same pattern as AudioManager playing sounds.
///
/// LIFE OF A KITCHEN:
///   1. Recipe starts (StepStarted 0)   -> pick a free 4-letter code, write the whole kitchen.
///   2. Every game event                 -> write just the fields that changed (Push).
///   3. Bake finished                    -> status "finished" + the result.
///   4. Leaving the scene (OnDestroy)    -> delete the kitchen. If the app is killed or loses
///      internet instead, Firebase deletes it for us (OnDisconnect), so no kitchen is left behind.
/// Guests can't host (the database rules need a signed-in host), so for them this does nothing.
/// </summary>
public class KitchenSession : MonoBehaviour
{
    public static KitchenSession Instance { get; private set; }

    /// <summary>Raised when the code or the helper count changes. The HUD pill listens.</summary>
    public static event Action Changed;

    public string Code { get; private set; }     // null until the kitchen exists
    public int HelperCount { get; private set; }

    // Letters that can't be confused (no I, L, O, 0, 1). Same list as the website and the rules.
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private const int MaxTries = 5;

    private DatabaseReference kitchenRef;
    private DatabaseReference helpersRef;
    private bool creating;

    // What we remember about the bake, so each write can send a complete little map.
    private readonly HashSet<string> addedThisStep = new();
    private readonly Dictionary<string, int> used = new();   // ingredient -> times added (egg reaches 2)
    private readonly HashSet<string> inView = new();         // markers the camera can see right now

    // ------------------------------------------------------------------ setup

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

    // Leaving the scene (Back to menu / Bake again): close the kitchen properly.
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (helpersRef != null) helpersRef.ValueChanged -= OnHelpersChanged;   // stop listening
        if (kitchenRef != null)
        {
            kitchenRef.OnDisconnect().Cancel();   // we're deleting it ourselves now
            kitchenRef.RemoveValueAsync();        // helpers' pages see "The kitchen has closed"
        }
    }

    // ------------------------------------------------------------------ game events -> database

    private void OnStepStarted(int index, RecipeStep step)
    {
        addedThisStep.Clear();
        if (index == 0)
        {
            used.Clear();
            if (Code == null) { CreateKitchen(); return; }   // first time: make the room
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

    // All ingredients are in: the chef is now stirring or baking.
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

    // ------------------------------------------------------------------ creating the kitchen

    private void CreateKitchen()
    {
        if (!DataManager.IsSignedIn || creating) return;   // guests play solo
        creating = true;
        // We need the chef's name for the helpers' screen ("amy's kitchen").
        DataManager.LoadPlayer(profile =>
        {
            if (this == null) return;   // scene closed while we waited
            string name = profile != null && !string.IsNullOrEmpty(profile.username) ? profile.username : "Baker";
            TryCode(name, 1);
        });
    }

    // Pick a random code, check nobody is using it, then claim it. Up to 5 tries.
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
            if (check.Result.Exists) { TryCode(hostName, attempt + 1); return; }   // taken: try another

            candidate.UpdateChildrenAsync(FullKitchen(hostName)).ContinueWithOnMainThread(write =>
            {
                if (this == null) return;
                // The rules refuse it if someone grabbed this code a moment earlier: just try again.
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

        // If the app dies or loses internet, the SERVER deletes the kitchen for us.
        kitchenRef.OnDisconnect().RemoveValue();

        // Count helpers live: this runs now, and again every time a helper joins, swipes or leaves.
        helpersRef = kitchenRef.Child("helpers");
        helpersRef.ValueChanged += OnHelpersChanged;

        Debug.Log("Kitchen open: " + code);
        Toast.Show("Kitchen " + code + " is open! Friends can join on the website.");
        Changed?.Invoke();
    }

    private void OnHelpersChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null) return;
        HelperCount = args.Snapshot != null ? (int)args.Snapshot.ChildrenCount : 0;
        Changed?.Invoke();
    }

    // ------------------------------------------------------------------ building the data

    // The whole kitchen, written once when it's created (spec §6.1).
    private Dictionary<string, object> FullKitchen(string hostName)
    {
        var data = StepFields();
        data["hostUid"] = DataManager.Uid;      // the rules check this is really us
        data["hostName"] = hostName;
        data["recipeId"] = DataManager.RecipeId;
        data["status"] = "baking";
        data["used"] = UsedMap();
        data["inView"] = SetToMap(inView);
        data["createdAt"] = ServerValue.Timestamp;   // the server fills in its own clock time
        data["updatedAt"] = ServerValue.Timestamp;
        return data;
    }

    // Everything about the CURRENT step.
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

    // Ingredients this step still needs, as { "butter": true }. null = nothing needed.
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

    // Firebase has no "set" type, so a set is stored as { "id": true, ... }. Empty = null (deleted).
    private static Dictionary<string, object> SetToMap(HashSet<string> set)
    {
        if (set.Count == 0) return null;
        var map = new Dictionary<string, object>();
        foreach (string id in set) map[id] = true;
        return map;
    }

    // ONE place that writes to the kitchen: add the time, then update only the given fields.
    private void Push(Dictionary<string, object> changes)
    {
        if (kitchenRef == null) return;   // no kitchen (guest, offline, or not created yet)
        changes["updatedAt"] = ServerValue.Timestamp;
        kitchenRef.UpdateChildrenAsync(changes);   // fire and forget: Firebase queues it if offline
    }

    private static string RandomCode()
    {
        var chars = new char[4];
        for (int i = 0; i < 4; i++) chars[i] = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        return new string(chars);
    }
}
