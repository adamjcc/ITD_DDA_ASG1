using System;
using System.Collections.Generic;
using UnityEngine;

public class RecipeController : MonoBehaviour
{
    public static event Action<int, RecipeStep> StepStarted;
    public static event Action<string> IngredientAdded;
    public static event Action<string> ActionRequested;
    public static event Action<int> StepCompleted;
    public static event Action BakeFinished;

    public static RecipeController Instance { get; private set; }

    public Recipe CurrentRecipe { get; private set; }
    public int StepIndex { get; private set; }
    public float ElapsedSeconds { get; private set; }
    public int WrongDrops { get; private set; }
    public float BakeQuality { get; private set; } = 1f;
    public bool IsRunning { get; private set; }
    public RecipeStep CurrentStep
    {
        get
        {
            if (CurrentRecipe == null || CurrentRecipe.steps == null || StepIndex >= CurrentRecipe.steps.Length)
            {
                return null;
            }

            return CurrentRecipe.steps[StepIndex];
        }
    }

    [SerializeField] private string recipeId = "golden_ball";
    /// <summary>The recipe's id ("golden_ball"). The cloud copy has no id field, so use this one.</summary>
    public string RecipeId => recipeId;
    [SerializeField] private bool autoCompleteActions = true;   // placeholder until Task 9
    [SerializeField] private string debugIngredient = "pineapple_slice";

    private readonly HashSet<string> addedThisStep = new();
    private bool waitingForAction;

    // Keep one recipe controller in the scene.
    private void Awake()
    {
        if (Instance != null)
        {
            // The Managers GameObject can also own other systems.
            enabled = false;
            Destroy(this);
            return;
        }
        Instance = this;
    }

    // Clear the shared reference when this controller is destroyed.
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Listen for the worktable being placed.
    private void OnEnable()
    {
        WorktablePlacer.WorktablePlaced += OnWorktablePlaced;
    }

    // Stop listening when the controller is disabled.
    private void OnDisable()
    {
        WorktablePlacer.WorktablePlaced -= OnWorktablePlaced;
    }

    // Task 10: load the recipe from Firebase when the worktable is placed. If that fails or takes
    // more than 5 s (no internet), use the copy in Resources. LoadRecipeJson always answers once,
    // within 5 s, so no spinner is needed.
    private void OnWorktablePlaced(Worktable table)
    {
        DataManager.LoadRecipeJson(json =>
        {
            if (this == null) return;   // left the scene while loading

            Recipe cloud = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<Recipe>(json);
            if (cloud != null && cloud.steps != null && cloud.steps.Length > 0)
            {
                StartRecipe(cloud);
                return;
            }

            Toast.Show("Offline: using the built-in recipe");
            StartRecipe(LoadLocalRecipe());
        });
    }

    // The recipe shipped inside the app (Resources/Data/golden_ball.json): the offline fallback.
    private Recipe LoadLocalRecipe()
    {
        TextAsset asset = Resources.Load<TextAsset>("Data/" + recipeId);
        if (asset == null)
        {
            Debug.LogError($"Recipe asset not found at Resources/Data/{recipeId}.", this);
            return null;
        }
        return JsonUtility.FromJson<Recipe>(asset.text);
    }

    // Add time once per frame while the recipe is running.
    private void Update()
    {
        if (IsRunning) ElapsedSeconds += Time.deltaTime;
    }

    // Reset the stats and start the first step.
    public void StartRecipe(Recipe recipe)
    {
        if (recipe == null || recipe.steps == null || recipe.steps.Length == 0)
        {
            Debug.LogError("Cannot start a recipe with no steps.", this);
            return;
        }

        foreach (RecipeStep step in recipe.steps)
        {
            if (step == null)
            {
                Debug.LogError("Cannot start a recipe with a missing step.", this);
                return;
            }
        }

        CurrentRecipe = recipe;
        ElapsedSeconds = 0f;
        WrongDrops = 0;
        BakeQuality = 1f;
        IsRunning = true;
        BeginStep(0);
    }

    // Check if we still need this ingredient for the current step.
    public bool IsNeeded(string ingredientId)
    {
        if (!IsRunning || waitingForAction || string.IsNullOrEmpty(ingredientId))
        {
            return false;
        }

        if (CurrentStep.ingredients == null || addedThisStep.Contains(ingredientId))
        {
            return false;
        }

        foreach (string requiredId in CurrentStep.ingredients)
        {
            if (requiredId == ingredientId) return true;
        }
        return false;
    }

    // Add the ingredient if needed, or count it as a wrong drop.
    public bool TryAdd(string ingredientId)
    {
        if (!IsNeeded(ingredientId))
        {
            WrongDrops++;
            return false;
        }

        addedThisStep.Add(ingredientId);
        IngredientAdded?.Invoke(ingredientId);

        // If anything is still missing, the ingredient was accepted but the step isn't done.
        foreach (string requiredId in CurrentStep.ingredients)
        {
            if (!addedThisStep.Contains(requiredId)) return true;
        }

        IngredientsDone();
        return true;
    }

    // Finish the action and save the quality if it was a bake.
    public void CompleteAction(float quality = 1f)
    {
        if (!IsRunning || !waitingForAction) return;

        if (CurrentStep.action == "bake")
        {
            BakeQuality = Mathf.Clamp01(quality);
        }

        waitingForAction = false;
        FinishStep();
    }

    // Clear the old checklist and tell listeners which step just started.
    private void BeginStep(int index)
    {
        StepIndex = index;
        addedThisStep.Clear();
        waitingForAction = false;
        RecipeStep step = CurrentStep;
        StepStarted?.Invoke(index, step);

        // An action-only step may have an empty or missing ingredients array.
        if (step.ingredients == null || step.ingredients.Length == 0)
        {
            IngredientsDone();
        }
    }

    // Finish an add-only step, or ask for the next action.
    private void IngredientsDone()
    {
        string action = CurrentStep.action;
        if (action == "add")
        {
            FinishStep();
            return;
        }

        int actionStepIndex = StepIndex;
        waitingForAction = true;
        ActionRequested?.Invoke(action);
        // A listener might already have finished the action and moved to the next step.
        if (autoCompleteActions && StepIndex == actionStepIndex)
        {
            CompleteAction();
        }
    }

    // Go to the next step, or announce that the recipe is finished.
    private void FinishStep()
    {
        StepCompleted?.Invoke(StepIndex);
        int nextStepIndex = StepIndex + 1;
        if (nextStepIndex == CurrentRecipe.steps.Length)
        {
            IsRunning = false;
            BakeFinished?.Invoke();
            return;
        }

        BeginStep(nextStepIndex);
    }

    // Start the recipe in the editor without AR (the table argument isn't used).
    [ContextMenu("Debug: Start recipe")]
    private void DebugStart()
    {
        OnWorktablePlaced(null);
    }

    // Test an ingredient from the Inspector before drag-and-drop is wired up.
    [ContextMenu("Debug: TryAdd debugIngredient")]
    private void DebugAdd()
    {
        bool accepted = TryAdd(debugIngredient);
        Debug.Log($"TryAdd({debugIngredient}): {accepted}", this);
    }
}
