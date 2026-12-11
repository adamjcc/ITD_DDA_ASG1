using UnityEngine;

/// <summary>
/// TASK 11 (Review Focus 4): if no ingredient card has been seen for 8 seconds while baking,
/// show a friendly tip on how to scan. Hide it the moment a card appears.
///
/// WHERE: on the GameHUD root, wired to SafeArea/ScanHint (switched OFF; its icon pulses).
///
/// THE TIMER IDEA: count "seconds since the last card appeared", reset on every IngredientAppeared,
/// and only count in the Baking state (no tip while placing the table).
/// </summary>
public class ScanHint : MonoBehaviour
{
    [SerializeField] private GameObject hint;
    [SerializeField] private float delay = 8f;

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
    }

    private void OnAppeared(IngredientView view)
    {
        sinceLastSeen = 0f;
        if (hint != null && hint.activeSelf) hint.SetActive(false);
    }
}
