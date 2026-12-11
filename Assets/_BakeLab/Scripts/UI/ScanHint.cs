using UnityEngine;

/// <summary>
/// TASK 11 (Review Focus 4): if no ingredient card has been seen for 12 seconds while baking,
/// show a small tip on how to scan for 6 seconds. Hide it the moment a card appears.
///
/// WHERE: on the GameHUD root, wired to SafeArea/ScanHint (switched OFF; its icon pulses).
///
/// THE TIMER IDEA: count "seconds since the last card appeared", reset on every IngredientAppeared,
/// and only count in the Baking state (no tip while placing the table).
/// </summary>
public class ScanHint : MonoBehaviour
{
    [SerializeField] private GameObject hint;
    [SerializeField] private float delay = 12f;
    [Tooltip("Hide the tip again after this long, so it never sits over the game.")]
    [SerializeField] private float showFor = 6f;

    private float sinceLastSeen;

    private void OnEnable()
    {
        IngredientTracker.IngredientAppeared += OnAppeared;
    }

    private void OnDisable()
    {
        IngredientTracker.IngredientAppeared -= OnAppeared;
    }

    private void Update()
    {
        if (hint == null) return;

        bool baking = GameManager.Instance != null && GameManager.Instance.State == GameState.Baking;
        if (!baking)
        {
            if (hint.activeSelf) hint.SetActive(false);
            sinceLastSeen = 0f;
            return;
        }

        sinceLastSeen += Time.deltaTime;
        // Check activeSelf first: calling SetActive every frame would restart PopIn.
        if (sinceLastSeen >= delay && !hint.activeSelf) hint.SetActive(true);

        // Shown long enough: hide it and start counting again (it comes back if still stuck).
        if (sinceLastSeen >= delay + showFor)
        {
            hint.SetActive(false);
            sinceLastSeen = 0f;
        }
    }

    private void OnAppeared(IngredientView view)
    {
        sinceLastSeen = 0f;
        if (hint != null && hint.activeSelf) hint.SetActive(false);
    }
}
