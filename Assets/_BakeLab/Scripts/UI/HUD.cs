using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the recipe's state on the GameHUD. It never decides anything itself:
/// it only listens to RecipeController and redraws (one owner of the state).
/// </summary>
public class HUD : MonoBehaviour
{
    [Header("Top bar")]
    [SerializeField] private TMP_Text stepLabel;          // "Step 2 of 6"
    [SerializeField] private TMP_Text timerLabel;         // "3:12"

    [Header("Instruction card")]
    [SerializeField] private GameObject instructionCard;  // hidden until the recipe starts
    [SerializeField] private TMP_Text titleLabel;         // "Cook the jam"
    [SerializeField] private TMP_Text instructionLabel;
    [SerializeField] private TMP_Text checklistLabel;     // "Sugar   Spices" (done ones struck through)

    [Header("Task panel")]
    [SerializeField] private TMP_Text countLabel;         // "2/6"
    [SerializeField] private TMP_Text progressLabel;      // "2 of 6 done"
    [SerializeField] private RectTransform progressFill;  // the bar's Fill: we stretch its right edge (keeps the rounded pill ends)
    [SerializeField] private TaskRow[] taskRows;          // one row per recipe step; spare rows get hidden

    [Header("Pantry")]
    [SerializeField] private PantryCardStatus[] pantryCards;

    [Header("Setup")]
    [Tooltip("Hidden while you're still placing the worktable (task panel, step chip...).")]
    [SerializeField] private GameObject[] hideUntilStarted;
    [SerializeField] private IngredientDefinition[] ingredients;   // the same 6 assets, for display names

    // Done ingredients use the deep orange so they read clearly on the cream card.
    private const string DoneColor = "#B65A17";

    private readonly Dictionary<string, string> namesById = new();
    private readonly HashSet<string> added = new();
    private RecipeStep step;
    private int stepIndex;
    private int stepsDone;
    private int total;
    private bool finished;

    // Look up each ingredient's display name by its ID, and start with the play UI hidden.
    private void Awake()
    {
        if (ingredients != null)
        {
            foreach (IngredientDefinition ingredient in ingredients)
            {
                if (ingredient == null || string.IsNullOrEmpty(ingredient.id)) continue;
                namesById[ingredient.id] = ingredient.displayName;
            }
        }

        SetStartedUI(false);
        if (instructionCard != null) instructionCard.SetActive(false);
        if (timerLabel != null) timerLabel.text = "0:00";
        RefreshPantry();
    }

    // Listen for changes to the recipe.
    private void OnEnable()
    {
        RecipeController.StepStarted += OnStepStarted;
        RecipeController.IngredientAdded += OnIngredientAdded;
        RecipeController.StepCompleted += OnStepCompleted;
        RecipeController.BakeFinished += OnBakeFinished;
    }

    // Stop listening when this HUD is disabled.
    private void OnDisable()
    {
        RecipeController.StepStarted -= OnStepStarted;
        RecipeController.IngredientAdded -= OnIngredientAdded;
        RecipeController.StepCompleted -= OnStepCompleted;
        RecipeController.BakeFinished -= OnBakeFinished;
    }

    // The timer counts every frame, so it's the one thing drawn in Update.
    private void Update()
    {
        RecipeController rc = RecipeController.Instance;
        if (timerLabel == null || rc == null || rc.CurrentRecipe == null) return;

        int seconds = Mathf.FloorToInt(rc.ElapsedSeconds);
        timerLabel.text = $"{seconds / 60}:{seconds % 60:00}";
    }

    // Show the new step and clear the previous step's checklist.
    private void OnStepStarted(int index, RecipeStep s)
    {
        step = s;
        stepIndex = index;
        stepsDone = index;
        finished = false;
        added.Clear();
        total = RecipeController.Instance.CurrentRecipe.steps.Length;

        SetStartedUI(true);
        if (instructionCard != null) instructionCard.SetActive(true);
        SetText(stepLabel, $"Step {index + 1} of {total}");
        SetText(titleLabel, step.title);
        SetText(instructionLabel, step.instruction);
        Refresh();
    }

    // Mark an accepted ingredient on the checklist.
    private void OnIngredientAdded(string id)
    {
        added.Add(id);
        Refresh();
    }

    // Update the progress bar and request a completion toast.
    private void OnStepCompleted(int index)
    {
        stepsDone = index + 1;
        Refresh();
        Toast.Show($"Step {index + 1} done!");
    }

    // The whole recipe is done: every row ticked, the card says so.
    private void OnBakeFinished()
    {
        finished = true;
        stepsDone = total;
        step = null;
        SetText(stepLabel, "All done!");
        SetText(titleLabel, "All done!");
        SetText(instructionLabel, "Your pineapple tarts are out of the oven.");
        Refresh();
        Toast.Show("Tarts are baked!");
    }

    // Redraw everything that depends on the step from the same few numbers.
    private void Refresh()
    {
        // (float) matters: 2 / 6 is 0 in integer maths, so the bar would never move.
        float progress = total > 0 ? stepsDone / (float)total : 0f;
        if (progressFill != null) progressFill.anchorMax = new Vector2(progress, 1f);
        SetText(countLabel, $"{stepsDone}/{total}");
        SetText(progressLabel, $"{stepsDone} of {total} done");

        RefreshChecklist();
        RefreshRows();
        RefreshPantry();
    }

    // "Add:  Sugar  +  Spices" under the instruction, crossing out ingredients that were added.
    private void RefreshChecklist()
    {
        if (checklistLabel == null) return;

        bool hasItems = !finished && step != null && step.ingredients != null && step.ingredients.Length > 0;
        checklistLabel.gameObject.SetActive(hasItems);   // the bake step has nothing to list
        if (!hasItems) return;

        StringBuilder checklist = new("<b>Add:</b>  ");
        for (int i = 0; i < step.ingredients.Length; i++)
        {
            string id = step.ingredients[i];
            if (i > 0) checklist.Append("  +  ");

            string item = ItemName(stepIndex, id);
            checklist.Append(added.Contains(id) ? $"<color={DoneColor}><s>{item}</s></color>" : item);
        }

        checklistLabel.text = checklist.ToString();
    }

    // The ingredient's name, plus "(1 of 2)" when the recipe uses it in more than one step,
    // so the player knows the egg is needed twice: once for the dough, once for the wash.
    private string ItemName(int index, string id)
    {
        RecipeStep[] steps = RecipeController.Instance?.CurrentRecipe?.steps;
        if (steps == null) return NameOf(id);

        int total = 0, nth = 0;
        for (int i = 0; i < steps.Length; i++)
        {
            if (steps[i].ingredients == null) continue;
            foreach (string needed in steps[i].ingredients)
            {
                if (needed != id) continue;
                total++;
                if (i <= index) nth = total;   // this step's use is the latest one counted so far
            }
        }
        return total > 1 ? $"{NameOf(id)} ({nth} of {total})" : NameOf(id);
    }

    // The small second line on each task row: what goes in at that step.
    private string RowDetail(RecipeStep[] steps, int index)
    {
        RecipeStep s = steps[index];
        if (s.action == "bake") return "Tray into the oven";

        StringBuilder detail = new();
        if (s.ingredients != null)
        {
            foreach (string id in s.ingredients)
            {
                if (detail.Length > 0) detail.Append(" + ");
                detail.Append(ItemName(index, id));
            }
        }
        if (s.action == "stir") detail.Append(detail.Length > 0 ? ", then stir" : "Stir");
        return detail.ToString();
    }

    // One row per recipe step: done, current or still to do.
    private void RefreshRows()
    {
        if (taskRows == null) return;
        RecipeStep[] steps = RecipeController.Instance != null && RecipeController.Instance.CurrentRecipe != null
            ? RecipeController.Instance.CurrentRecipe.steps
            : null;

        for (int i = 0; i < taskRows.Length; i++)
        {
            if (taskRows[i] == null) continue;
            bool used = steps != null && i < steps.Length;
            taskRows[i].gameObject.SetActive(used);
            if (!used) continue;

            int state = i < stepsDone ? TaskRow.Done : i == stepIndex ? TaskRow.Current : TaskRow.ToDo;
            taskRows[i].Set(steps[i].title, RowDetail(steps, i), state);
        }
    }

    // Pantry chips: "Next" if the current step still wants it, "In bowl" if it's been used, else "Needed".
    private void RefreshPantry()
    {
        if (pantryCards == null) return;
        RecipeController rc = RecipeController.Instance;
        RecipeStep[] steps = rc != null && rc.CurrentRecipe != null ? rc.CurrentRecipe.steps : null;

        foreach (PantryCardStatus card in pantryCards)
        {
            if (card == null) continue;
            string id = card.IngredientId;

            int state = PantryCardStatus.Needed;
            if (steps != null)
            {
                if (!finished && rc.IsNeeded(id)) state = PantryCardStatus.Next;
                else if (finished || added.Contains(id) || UsedBefore(steps, id)) state = PantryCardStatus.InBowl;
            }
            card.Set(state);
        }
    }

    // Was this ingredient part of a step that's already finished?
    private bool UsedBefore(RecipeStep[] steps, string id)
    {
        for (int i = 0; i < stepsDone && i < steps.Length; i++)
        {
            if (steps[i].ingredients == null) continue;
            foreach (string needed in steps[i].ingredients)
            {
                if (needed == id) return true;
            }
        }
        return false;
    }

    private void SetStartedUI(bool started)
    {
        if (hideUntilStarted == null) return;
        foreach (GameObject g in hideUntilStarted)
        {
            if (g != null) g.SetActive(started);
        }
    }

    private string NameOf(string id) => namesById.TryGetValue(id, out string name) ? name : id;

    // A missing Inspector reference shouldn't crash the recipe (errors inside an event stop the caller too).
    private static void SetText(TMP_Text label, string text)
    {
        if (label != null) label.text = text;
    }
}
