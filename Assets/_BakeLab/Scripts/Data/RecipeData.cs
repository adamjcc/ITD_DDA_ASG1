using System;

[Serializable]
public class Recipe
{
    public string id;
    public string name;
    public RecipeStep[] steps;
}

[Serializable]
public class RecipeStep
{
    public string title;
    public string instruction;
    public string[] ingredients;
    public string action;
}
