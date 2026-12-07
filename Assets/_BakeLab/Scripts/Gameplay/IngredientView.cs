using UnityEngine;

public class IngredientView : MonoBehaviour
{
    public IngredientDefinition Definition { get; private set; }
    public bool IsVisible { get; private set; }

    [SerializeField] private Transform pieceHome;
    [SerializeField] private GameObject resetButton; // shown only when piece is away from cam
    [SerializeField] private InfoPanel infoPanel;
    private IngredientPiece piece;


    public void Init(IngredientDefinition def) // stores definition & names the GameObject after its id, helps when debugging
    {
        Definition = def;
        gameObject.name = def.id;
    }

    public void SetVisible(bool visible) // stores the flag + turns the GameObject on / off
    {
        IsVisible = visible;
        gameObject.SetActive(visible);
    }


    public void ResetPiece()
    {

    }

    public void ShowInfo()
    {

    }

    private void Update()
    {

    }

}
