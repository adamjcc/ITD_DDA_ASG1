using System;

/// <summary>shape of a recipe json (Resources/Data or recipes/{id} in firebase)</summary>
[Serializable]
public class Recipe
{
    public string id;
    public string name;
    public RecipeStep[] steps;
}

/// <summary>one step, action is "add", "stir" or "bake"</summary>
[Serializable]
public class RecipeStep
{
    public string title;
    public string instruction;
    public string[] ingredients;
    public string action;
}
