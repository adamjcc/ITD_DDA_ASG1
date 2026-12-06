using UnityEngine;

// Debug helper: logs when IngredientTracker announces an ingredient appearing or being lost.
public class IngredientEventLogger : MonoBehaviour
{
    private void OnEnable()
    {
        // Subscribe: "when the tracker raises this event, call my method"
        IngredientTracker.IngredientAppeared += OnAppeared;
        IngredientTracker.IngredientLost += OnLost;
    }

    private void OnDisable()
    {
        // Unsubscribe the exact same methods, so a disabled logger stops listening
        IngredientTracker.IngredientAppeared -= OnAppeared;
        IngredientTracker.IngredientLost -= OnLost;
    }

    // Each method must match Action<IngredientView>: takes one IngredientView, returns nothing
    private void OnAppeared(IngredientView view)
    {
        Debug.Log($"Appeared: {Describe(view)}");
    }

    private void OnLost(IngredientView view)
    {
        Debug.Log($"Lost: {Describe(view)}");
    }

    // Guards against a null Definition, so the logger explains the problem instead of throwing
    private string Describe(IngredientView view)
    {
        if (view == null) return "(null view)";
        if (view.Definition == null) return $"{view.name} (Definition is null: is Init() filled in?)";
        return view.Definition.id;
    }
}