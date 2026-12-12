using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// runs the recipe: which step were on, what ingredients it still needs, the timer and wrong drops
/// other scripts dont poll it, they listen to the static events (StepStarted, IngredientAdded etc)
/// </summary>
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

    /// <summary>recipe id (golden_ball or open_tart) picked on the menu, the cloud copy has no id so use this</summary>
    public string RecipeId => RecipeChoice.Current;

    private readonly HashSet<string> addedThisStep = new();
    private bool waitingForAction;

    // only one recipe controller in the scene
    private void Awake()
    {
        if (Instance != null)
        {
            // _Managers has other scripts on it too so only remove this component
            enabled = false;
            Destroy(this);
            return;
        }
        Instance = this;
    }

    // clear the shared ref when destroyed
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        WorktablePlacer.WorktablePlaced += OnWorktablePlaced;
    }

    private void OnDisable()
    {
        WorktablePlacer.WorktablePlaced -= OnWorktablePlaced;
    }

    // loads the recipe from firebase when the table is placed, if it fails or takes over 5s (no internet)
    // it uses the copy in Resources instead. LoadRecipeJson always answers once within 5s so no spinner needed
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

    // the recipe that ships in the app (Resources/Data/{id}.json), offline fallback
    private Recipe LoadLocalRecipe()
    {
        TextAsset asset = Resources.Load<TextAsset>("Data/" + RecipeId);
        if (asset == null)
        {
            Debug.LogError($"Recipe asset not found at Resources/Data/{RecipeId}.", this);
            return null;
        }
        return JsonUtility.FromJson<Recipe>(asset.text);
    }

    // add time every frame while the recipe runs
    private void Update()
    {
        if (IsRunning) ElapsedSeconds += Time.deltaTime;
    }

    // reset the stats and start step 1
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

    // does the current step still need this ingredient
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

    // add it if needed, otherwise its a wrong drop
    public bool TryAdd(string ingredientId)
    {
        if (!IsNeeded(ingredientId))
        {
            WrongDrops++;
            return false;
        }

        addedThisStep.Add(ingredientId);
        IngredientAdded?.Invoke(ingredientId);

        // still something missing, so accepted but the step isnt done
        foreach (string requiredId in CurrentStep.ingredients)
        {
            if (!addedThisStep.Contains(requiredId)) return true;
        }

        IngredientsDone();
        return true;
    }

    // finish the action, and save the quality if it was the bake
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

    // clear the old checklist and tell listeners which step started
    private void BeginStep(int index)
    {
        StepIndex = index;
        addedThisStep.Clear();
        waitingForAction = false;
        RecipeStep step = CurrentStep;
        StepStarted?.Invoke(index, step);

        // an action only step might have an empty or missing ingredients array
        if (step.ingredients == null || step.ingredients.Length == 0)
        {
            IngredientsDone();
        }
    }

    // finish an add only step, or ask for the action (stir/bake)
    private void IngredientsDone()
    {
        string action = CurrentStep.action;
        if (action == "add")
        {
            FinishStep();
            return;
        }

        waitingForAction = true;
        ActionRequested?.Invoke(action);
    }

    // go to the next step, or say the recipe is finished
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
}
