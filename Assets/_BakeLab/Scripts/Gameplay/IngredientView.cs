using UnityEngine;

public class IngredientView : MonoBehaviour
{
    public IngredientDefinition Definition { get; private set; }
    public bool IsVisible { get; private set; }

    [SerializeField] private Transform pieceHome;
    private IngredientPiece piece;

    [SerializeField] private GameObject resetButton; // shown only when piece is away from cam
    [SerializeField] private InfoPanel infoPanel;

    public void Init(IngredientDefinition def) // stores definition & names the GameObject after its id, helps when debugging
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

    public void SetVisible(bool visible) // stores the flag + turns the GameObject on / off
    {
        IsVisible = visible;
        gameObject.SetActive(visible);
    }


    public void ResetPiece()
    {
        piece.ReturnHome();
    }

    // Task 6 fallback (Add button): same result as dropping the piece in the bowl, without dragging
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
