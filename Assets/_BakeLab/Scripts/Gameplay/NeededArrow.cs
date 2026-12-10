using UnityEngine;

/// <summary>
/// TASK 6 PART B: the "needed" arrow. A bobbing arrow floats above an ingredient while the
/// recipe needs it, and a toast says "Butter spotted!" when it first shows. ("Aware when others appear", +5.)
///
/// WHERE: on each ingredient prefab ROOT (next to IngredientView). Already built and wired:
///     butter (IngredientView, NeededArrow)
///     └── Arrow (off; FaceCamera, so it always faces you) -> "arrow"
///         └── Bob (Animator playing ArrowBob)
///             └── arrow mesh (tip points down)
///
/// WHY NO TRACKING CODE: IngredientView switches the whole ingredient off when its marker
/// is lost. That runs OnDisable, and finding it again runs OnEnable. So OnEnable IS "it appeared".
///
/// FUNCTIONS
///   Awake             : cache the IngredientView (it knows this ingredient's id and name).
///   OnEnable          : subscribe to 2 recipe events, then Refresh (the ingredient just appeared).
///   OnDisable         : unsubscribe, and hide the arrow.
///   OnStepStarted / OnIngredientAdded : what's needed changed, so Refresh.
///   Refresh           : show or hide the arrow; toast when it switches ON.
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
        // Hide the arrow too, so it starts hidden next time and the toast can fire again.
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
        bool arrowSettingOn = PlayerPrefs.GetInt("arrow", 1) == 1;   // Settings > Guide arrow (SettingToggle)
        bool needed = arrowSettingOn && recipe != null && recipe.IsNeeded(view.Definition.id);
        if (arrow.activeSelf == needed) return;

        if (needed)
        {
            Toast.Show(view.Definition.displayName + " spotted! Drag it into the bowl.");
        }

        arrow.SetActive(needed);
    }
}
