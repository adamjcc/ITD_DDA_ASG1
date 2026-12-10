using System;
using UnityEngine;

/// <summary>The three moments of the Main scene. Only GameManager changes between them.</summary>
public enum GameState { PlaceTable, Baking, Results }

/// <summary>
/// TASK 8: the Main scene's "director". It owns ONE thing: which state the game is in.
/// Panels never decide when to show themselves; they listen to StateChanged (see ShowInState).
///
/// WHERE: on _Managers in BakeLab_Main (next to RecipeController and WorktablePlacer).
///        You add it yourself: select _Managers -> Add Component -> GameManager.
///
/// FLOW:  Start -> PlaceTable  --(WorktablePlacer.WorktablePlaced)-->  Baking
///                              --(RecipeController.BakeFinished)-->    Results
///
/// FUNCTIONS
///   Awake        : singleton guard (same pattern as RecipeController) + the Task 11 frame-rate line.
///   OnEnable / OnDisable : subscribe / unsubscribe the two listeners.
///   Start        : GoTo(GameState.PlaceTable) so every panel gets told the starting state.
///   GoTo         : THE ONLY way to change state. Store it, then raise StateChanged.
///   OnWorktablePlaced / OnBakeFinished : the two listeners; each is one GoTo call.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static event Action<GameState> StateChanged;
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        // The AR camera only runs at 30 fps anyway; rendering at 60 just heats the phone.
        Application.targetFrameRate = 30;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnEnable()
    {
        RecipeController.BakeFinished += OnBakeFinished;
        WorktablePlacer.WorktablePlaced += OnWorktablePlaced;
    }

    private void OnDisable()
    {
        RecipeController.BakeFinished -= OnBakeFinished;
        WorktablePlacer.WorktablePlaced -= OnWorktablePlaced;
    }

    private void Start()
    {
        GoTo(GameState.PlaceTable);
        // Why Start and not Awake? Panels subscribe in their OnEnable. By Start, every
        // object's OnEnable has run, so nobody misses the first StateChanged.
    }

    /// <summary>Change state and tell everyone. Call this, never set State directly.</summary>
    public void GoTo(GameState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }

    private void OnWorktablePlaced(Worktable table)
    {
        GoTo(GameState.Baking);
    }

    private void OnBakeFinished()
    {
        GoTo(GameState.Results);
    }
}
