using UnityEngine;

// Helps add option to right-click menu, to make assets
[CreateAssetMenu(fileName = "NewIngredient", menuName = "BakeLab/Ingredient")]

public class IngredientDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public GameObject prefab;
    public string markerName;
    [TextArea] public string fact;
    public IngredientPiece piecePrefab;
}
