using UnityEngine;

/// <summary>
/// The pineapple balls on the baking tray. Hidden until the Bake step; then they pop in looking
/// raw (pale). When the tray comes out of the oven they turn golden, or darker if over/under-baked.
///
/// WHERE: Worktable › tray › Balls (this script). Its children are the 6 ball models (switched off).
///
/// HOW: one "look" per state, set on every ball:
///   raw    -> 'rawMaterial' (plain pale dough)
///   baked  -> the model's own golden texture, tinted by how good the timing was
/// RecipeController.BakeQuality says how good the timing was: 1 = perfect, 0.5 = close, 0.2 = off.
/// </summary>
public class TrayBalls : MonoBehaviour
{
    [SerializeField] private Renderer[] balls;
    [SerializeField] private Material rawMaterial;

    private Material[] bakedMaterials;     // each ball's original (golden) material, remembered
    private MaterialPropertyBlock block;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        bakedMaterials = new Material[balls.Length];
        for (int i = 0; i < balls.Length; i++) bakedMaterials[i] = balls[i].sharedMaterial;
        ShowBalls(false);
    }

    private void OnEnable()
    {
        RecipeController.ActionRequested += OnAction;
        RecipeController.BakeFinished += OnBakeFinished;
        RecipeController.StepStarted += OnStepStarted;
    }

    private void OnDisable()
    {
        RecipeController.ActionRequested -= OnAction;
        RecipeController.BakeFinished -= OnBakeFinished;
        RecipeController.StepStarted -= OnStepStarted;
    }

    private void OnStepStarted(int index, RecipeStep step)
    {
        if (index == 0) ShowBalls(false);   // new recipe: empty tray
    }

    private void OnAction(string action)
    {
        if (action != "bake") return;
        for (int i = 0; i < balls.Length; i++)
        {
            balls[i].sharedMaterial = rawMaterial;
            balls[i].SetPropertyBlock(null);   // no tint on raw dough
        }
        ShowBalls(true);
    }

    private void OnBakeFinished()
    {
        float quality = RecipeController.Instance != null ? RecipeController.Instance.BakeQuality : 1f;
        // perfect = the texture as it is; close = a little pale; off = dark brown (burnt)
        Color tint = quality >= 1f ? Color.white
                   : quality >= 0.5f ? new Color(1f, 0.93f, 0.82f)
                   : new Color(0.55f, 0.36f, 0.22f);
        for (int i = 0; i < balls.Length; i++)
        {
            balls[i].sharedMaterial = bakedMaterials[i];
            balls[i].GetPropertyBlock(block);
            block.SetColor("_BaseColor", tint);
            balls[i].SetPropertyBlock(block);
        }
    }

    private void ShowBalls(bool show)
    {
        foreach (Renderer ball in balls)
        {
            if (ball == null) continue;
            // Each ball sits inside a holder with PopIn, so switching the holder on plays the pop.
            PopIn holder = ball.GetComponentInParent<PopIn>(true);
            GameObject toggle = holder != null ? holder.gameObject : ball.gameObject;
            toggle.SetActive(show);
        }
    }
}
