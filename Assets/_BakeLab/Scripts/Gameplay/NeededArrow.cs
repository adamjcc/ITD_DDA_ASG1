using UnityEngine;

/// <summary>
/// bobbing arrow above an ingredient while the recipe needs it, plus a "Butter spotted!" toast when it first shows
/// on each ingredient prefab root next to IngredientView
/// no tracking code needed: IngredientView turns the ingredient off when its marker is lost,
/// so OnEnable basically means "it appeared"
/// </summary>
public class NeededArrow : MonoBehaviour
{
    [Tooltip("The Arrow child. Starts switched off.")]
    [SerializeField] private GameObject arrow;

    private IngredientView view;

    private void Awake()
    {
        view = GetComponent<IngredientView>();
    }

    private void OnEnable()
    {
        RecipeController.StepStarted += OnStepStarted;
        RecipeController.IngredientAdded += OnIngredientAdded;
        Refresh();
    }

    private void OnDisable()
    {
        // hide the arrow too so it starts hidden next time and the toast can fire again
        RecipeController.StepStarted -= OnStepStarted;
        RecipeController.IngredientAdded -= OnIngredientAdded;
        if (arrow != null)
        {
            arrow.SetActive(false);
        }
    }

    private void OnStepStarted(int index, RecipeStep step)
    {
        Refresh();
    }

    private void OnIngredientAdded(string id)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (arrow == null || view == null || view.Definition == null)
        {
            return;
        }

        RecipeController recipe = RecipeController.Instance;
        bool needed = recipe != null && recipe.IsNeeded(view.Definition.id);
        if (arrow.activeSelf == needed) return;

        if (needed)
        {
            Toast.Show(view.Definition.displayName + " spotted! Drag it into the bowl.");
        }

        arrow.SetActive(needed);
    }
}
