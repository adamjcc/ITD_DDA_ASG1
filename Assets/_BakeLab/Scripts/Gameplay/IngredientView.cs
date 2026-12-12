using UnityEngine;

/// <summary>
/// one ingredient shown on its AR card (model, piece, info and buttons)
/// </summary>
public class IngredientView : MonoBehaviour
{
    public IngredientDefinition Definition { get; private set; }
    public bool IsVisible { get; private set; }

    [SerializeField] private Transform pieceHome;
    private IngredientPiece piece;

    [SerializeField] private GameObject resetButton;   // only shown when the piece is away from its card
    [SerializeField] private InfoPanel infoPanel;

    public void Init(IngredientDefinition def)   // names the object after its id, helps when looking in the hierarchy
    {
        Definition = def;
        gameObject.name = def.id;
        if (def.piecePrefab != null)
        {
            piece = Instantiate(def.piecePrefab, pieceHome);
            piece.Setup(def.id, pieceHome);
        }
        else
        {
            Debug.LogWarning($"Piece prefab is null! ({gameObject.name})");
        }
    }

    public void SetVisible(bool visible)   // saves the flag and turns the object on/off
    {
        IsVisible = visible;
        gameObject.SetActive(visible);
    }


    public void ResetPiece()
    {
        piece.ReturnHome();
    }

    // Add button fallback, same as dropping the piece in the bowl but without dragging
    public void AddToBowl()
    {
        if (RecipeController.Instance == null || Worktable.Current == null || piece == null) return;
        if (RecipeController.Instance.TryAdd(Definition.id)) piece.PlayIntoBowl(Worktable.Current.BowlPoint);
        else { Toast.Show("Not this step!"); AudioManager.Play("nope"); }
    }

    public void ShowInfo()
    {
        if (infoPanel.IsOpen)
        {
            infoPanel.Hide();
        }
        else
        {
            infoPanel.Show(Definition.displayName, Definition.fact);
        }
    }

    private void Update()
    {
        if (piece != null && resetButton != null)
        {
            resetButton.SetActive(!piece.IsHome);
        }
        else
        {
            Debug.LogWarning($"Piece or resetButton are empty! ({name}, {this})");
        }
    }
}
