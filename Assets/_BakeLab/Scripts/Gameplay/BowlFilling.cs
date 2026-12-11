using UnityEngine;

/// <summary>
/// The mixture inside the bowl: a flat disc that rises and changes colour each time an
/// ingredient goes in (golden jam first, then a pale dough). At the bake step the dough has
/// been rolled into balls (TrayBalls), so the bowl empties.
///
/// WHERE: Worktable › Bowl › Contents › Filling (a flattened cylinder, this script, starts hidden).
///
/// HOW: two numbers drive everything:
///   fill   0..1  how full the bowl is (one step up per ingredient)
///   colour       the mixture colour, blended half-way towards each new ingredient's colour
/// Update() slides the disc towards those targets a little every frame (Lerp), so it eases
/// up instead of jumping. The bowl is round and wider at the top, so the disc gets wider as it rises.
/// </summary>
public class BowlFilling : MonoBehaviour
{
    [SerializeField] private Renderer disc;
    [SerializeField] private int totalAdds = 7;            // pineapple, sugar, spices, flour, butter, egg, egg
    [SerializeField] private float emptyY = 0.006f;        // local height of the bowl floor
    [SerializeField] private float fullY = 0.040f;         // how high the mixture gets
    [SerializeField] private float emptyRadius = 0.034f;   // disc radius at the floor
    [SerializeField] private float fullRadius = 0.056f;    // disc radius near the top

    private int added;
    private float fill, shownFill;
    private Color colour, shownColour;
    private MaterialPropertyBlock block;   // lets us recolour ONE renderer without copying the material

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        ResetBowl();
    }

    private void OnEnable()
    {
        RecipeController.IngredientAdded += OnAdded;
        RecipeController.StepStarted += OnStepStarted;
        RecipeController.ActionRequested += OnAction;
    }

    private void OnDisable()
    {
        RecipeController.IngredientAdded -= OnAdded;
        RecipeController.StepStarted -= OnStepStarted;
        RecipeController.ActionRequested -= OnAction;
    }

    private void OnStepStarted(int index, RecipeStep step)
    {
        if (index == 0) ResetBowl();   // a fresh recipe = an empty bowl
    }

    private void OnAdded(string id)
    {
        added++;
        fill = Mathf.Clamp01((float)added / totalAdds);
        // The first ingredient sets the colour; after that each one pulls the mix half-way to its colour.
        colour = added == 1 ? ColourOf(id) : Color.Lerp(colour, ColourOf(id), 0.5f);
        if (disc != null) disc.gameObject.SetActive(true);
    }

    private void OnAction(string action)
    {
        if (action == "bake") fill = 0f;   // the dough went onto the tray as balls
    }

    private void ResetBowl()
    {
        added = 0;
        fill = shownFill = 0f;
        colour = shownColour = ColourOf("pineapple_slice");
        if (disc != null) disc.gameObject.SetActive(false);
    }

    private static Color ColourOf(string id)
    {
        switch (id)
        {
            case "pineapple_slice": return new Color32(0xF2, 0xB1, 0x34, 0xFF);   // golden jam
            case "sugar":           return new Color32(0xF6, 0xC8, 0x5A, 0xFF);   // glossier, lighter
            case "spices":          return new Color32(0xC8, 0x7E, 0x2E, 0xFF);   // warm brown
            case "flour":           return new Color32(0xF4, 0xE8, 0xCC, 0xFF);   // pale
            case "butter":          return new Color32(0xF7, 0xE0, 0x9A, 0xFF);   // buttery
            case "egg":             return new Color32(0xF8, 0xD0, 0x5C, 0xFF);   // yolky
            default:                return Color.white;
        }
    }

    private void Update()
    {
        if (disc == null) return;
        float k = 6f * Time.deltaTime;
        shownFill = Mathf.Lerp(shownFill, fill, k);
        shownColour = Color.Lerp(shownColour, colour, k);

        if (fill <= 0f && shownFill < 0.02f && disc.gameObject.activeSelf) disc.gameObject.SetActive(false);

        float r = Mathf.Lerp(emptyRadius, fullRadius, shownFill);
        Transform t = disc.transform;
        t.localPosition = new Vector3(0f, Mathf.Lerp(emptyY, fullY, shownFill), 0f);
        t.localScale = new Vector3(r * 2f, Mathf.Lerp(0.002f, 0.010f, shownFill), r * 2f);   // Unity's cylinder is 1 wide, 2 tall

        disc.GetPropertyBlock(block);
        block.SetColor("_BaseColor", shownColour);   // URP Lit colour
        disc.SetPropertyBlock(block);
    }
}
