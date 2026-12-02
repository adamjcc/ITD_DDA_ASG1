using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class IngredientTracker : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager manager;
    [SerializeField] IngredientDefinition[] ingredients;
    public static event Action<IngredientView> IngredientAppeared;
    public static event Action<IngredientView> IngredientLost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
