using System;
using UnityEngine;

/// <summary>the 3 states of the main scene, only GameManager changes them</summary>
public enum GameState { PlaceTable, Baking, Results }

/// <summary>
/// keeps track of which state the main scene is in: PlaceTable -> Baking (table placed) -> Results (bake finished)
/// panels dont decide when to show, they listen to StateChanged (see ShowInState)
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

        // AR camera only runs at 30fps anyway, 60 just heats up the phone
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
        // Start not Awake, panels subscribe in OnEnable and by Start all of them have run so nobody misses the first StateChanged
    }

    /// <summary>change state and tell everyone, always use this instead of setting State</summary>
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
