using UnityEngine;

// adds it to the right click create menu so we can make the assets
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
