using UnityEngine;

/// <summary>
/// TASK 11 (Review Focus 4): if no ingredient card has been seen for 8 seconds while baking,
/// show a friendly tip on how to scan. Hide it the moment a card appears.
///
/// WHERE: already added on the GameHUD root, wired to SafeArea/ScanHint (a card in the HUD style,
///        switched OFF). Its icon has the ReticlePulse animation, so it pulses while visible.
///
/// THE TIMER IDEA: keep "seconds since the last card appeared". Reset it to 0 on every
/// IngredientAppeared. Only count while the game is in the Baking state (no tip while placing the table).
///
/// FUNCTIONS
///   OnEnable / OnDisable : IngredientTracker.IngredientAppeared += / -= OnAppeared.
///   Update     : if baking, add Time.deltaTime; when it passes 'delay', show the hint (only once per gap).
///   OnAppeared : timer = 0, hide the hint.
/// </summary>
public class ScanHint : MonoBehaviour
{
    [SerializeField] private GameObject hint;
    [SerializeField] private float delay = 8f;

    private float sinceLastSeen;

    private void OnEnable()
    {
        // TODO: IngredientTracker.IngredientAppeared += OnAppeared;
    }

    private void OnDisable()
    {
        // TODO: IngredientTracker.IngredientAppeared -= OnAppeared;
    }

    private void Update()
    {
        // TODO:
        // 1. Only while baking:
        //      bool baking = GameManager.Instance != null && GameManager.Instance.State == GameState.Baking;
        //      if (!baking) { if (hint.activeSelf) hint.SetActive(false); return; }
        // 2. sinceLastSeen += Time.deltaTime;
        // 3. if (sinceLastSeen >= delay && !hint.activeSelf) hint.SetActive(true);
        // Checking activeSelf first avoids calling SetActive every frame (it restarts PopIn each time).
    }

    private void OnAppeared(IngredientView view)
    {
        // TODO: sinceLastSeen = 0f;  if (hint != null) hint.SetActive(false);
    }
}
