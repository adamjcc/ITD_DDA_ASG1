using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// whats on the baking tray, 6 balls or 6 tarts depending on the recipe. hidden until the bake step, then they pop in raw (pale pastry)
/// when the tray comes out they go golden, or paler/darker depending on BakeQuality (1 perfect, 0.5 close, 0.2 off)
/// </summary>
public class TrayBalls : MonoBehaviour
{
    [SerializeField] private Renderer[] balls;
    [SerializeField] private Renderer[] tarts;   // same 6 spots but for the tarts
    [SerializeField] private Material rawMaterial;

    // each pieces own golden materials, saved so we can undo the raw look after baking
    private readonly Dictionary<Renderer, Material[]> bakedMaterials = new();
    private MaterialPropertyBlock block;

    // the set this recipe uses
    private Renderer[] Pieces => RecipeChoice.IsTarts ? tarts : balls;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        Remember(balls);
        Remember(tarts);
        Show(balls, false);
        Show(tarts, false);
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
        // new recipe, empty tray
        if (index == 0)
        {
            Show(balls, false);
            Show(tarts, false);
        }
    }

    private void OnAction(string action)
    {
        if (action != "bake") return;

        foreach (Renderer piece in Pieces)
        {
            piece.sharedMaterials = RawLook(piece);
            piece.SetPropertyBlock(null);   // no tint on raw dough
        }
        Show(Pieces, true);
    }

    private void OnBakeFinished()
    {
        float quality = RecipeController.Instance != null ? RecipeController.Instance.BakeQuality : 1f;

        // perfect = texture as it is, close = a bit pale, off = dark brown (burnt)
        Color tint = Color.white;
        if (quality < 0.5f)
        {
            tint = new Color(0.55f, 0.36f, 0.22f);
        }
        else if (quality < 1f)
        {
            tint = new Color(1f, 0.93f, 0.82f);
        }

        foreach (Renderer piece in Pieces)
        {
            piece.sharedMaterials = bakedMaterials[piece];
            piece.GetPropertyBlock(block);
            block.SetColor("_BaseColor", tint);
            piece.SetPropertyBlock(block);
        }
    }

    private void Remember(Renderer[] pieces)
    {
        foreach (Renderer piece in pieces)
        {
            if (piece != null) bakedMaterials[piece] = piece.sharedMaterials;
        }
    }

    // raw look, all the pastry materials become pale dough, jam stays the same
    private Material[] RawLook(Renderer piece)
    {
        Material[] baked = bakedMaterials[piece];
        Material[] raw = new Material[baked.Length];
        for (int i = 0; i < baked.Length; i++)
        {
            bool isJam = baked[i] != null && baked[i].name.Contains("Jam");
            raw[i] = isJam ? baked[i] : rawMaterial;
        }
        return raw;
    }

    private static void Show(Renderer[] pieces, bool show)
    {
        foreach (Renderer piece in pieces)
        {
            if (piece == null) continue;
            PopIn holder = piece.GetComponentInParent<PopIn>(true);
            GameObject toggle = holder != null ? holder.gameObject : piece.gameObject;
            toggle.SetActive(show);
        }
    }
}
