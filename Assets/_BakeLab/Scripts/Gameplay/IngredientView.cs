using UnityEngine;

public class IngredientView : MonoBehaviour
{
    public IngredientDefinition Definition { get; private set; }

    public bool IsVisible { get; private set; }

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
}
