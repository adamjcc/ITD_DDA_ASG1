using UnityEngine;

/// <summary>
/// if no ingredient card has been seen for 12s while baking, show a small how to scan tip for 6s
/// hides as soon as a card shows up, only counts in the Baking state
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
        // check activeSelf first, calling SetActive every frame would restart PopIn
        if (sinceLastSeen >= delay && !hint.activeSelf) hint.SetActive(true);

        // shown long enough, hide it and start counting again (comes back if still stuck)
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
