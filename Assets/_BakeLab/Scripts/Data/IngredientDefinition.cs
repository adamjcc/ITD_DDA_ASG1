using UnityEngine;

// Helps add option to right-click menu, to make assets
[CreateAssetMenu(fileName = "NewIngredient", menuName = "BakeLab/Ingredient")]
public class IngredientDefinition : ScriptableObject
{
    string id;
    string displayName;
    GameObject prefab;
    string markerName;
    [TextArea] string fact;
}
