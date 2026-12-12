using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// listens to the AR image tracking and shows/hides the right ingredient on each card
/// fires IngredientAppeared / IngredientLost so the sound, kitchen and arrows can react
/// </summary>
public class IngredientTracker : MonoBehaviour
{
    public static event Action<IngredientView> IngredientAppeared;
    public static event Action<IngredientView> IngredientLost;


    [SerializeField] private ARTrackedImageManager manager;
    [SerializeField] private IngredientDefinition[] ingredients;

    // marker name -> the ingredient to show on it
    private readonly Dictionary<string, IngredientView> viewsByMarker = new();   // readonly = we can add to it, but the variable always points to this one dictionary

    // trackable id -> marker name, needed cos removed images only give us the id
    private readonly Dictionary<TrackableId, string> markerById = new();


    private void Awake()
    {
        // spawn every ingredient prefab once, hidden, and store it by its marker name
        foreach (IngredientDefinition ingredient in ingredients)
        {
            if (ingredient.prefab != null)
            {
                GameObject newIngredient = Instantiate(ingredient.prefab);
                IngredientView ingredientView = newIngredient.GetComponent<IngredientView>();

                if (ingredientView != null)
                {
                    ingredientView.Init(ingredient);
                    ingredientView.SetVisible(false);

                    viewsByMarker[ingredient.markerName] = ingredientView;
                }
                else
                {
                    Debug.LogWarning($"Prefab {ingredient.markerName} has no IngredientView!");
                }
            }
            else
            {
                Debug.LogWarning($"Ingredient prefab is null!");
            }
        }
    }

    private void OnEnable()
    {
        if (manager != null)
        {
            manager.trackablesChanged.AddListener(OnTrackablesChanged);
        }
    }
    private void OnDisable()
    {
        if (manager != null)
        {
            manager.trackablesChanged.RemoveListener(OnTrackablesChanged);
        }
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // added: remember which marker this trackable is, then handle it
        foreach (ARTrackedImage trackedImage in args.added)
        {
            markerById[trackedImage.trackableId] = trackedImage.referenceImage.name;
            HandleImage(trackedImage);
        }
        foreach (ARTrackedImage trackedImage in args.updated)
        {
            HandleImage(trackedImage);
        }
        // removed: look up the marker by its TrackableId and hide that ingredient
        foreach (KeyValuePair<TrackableId, ARTrackedImage> lostObj in args.removed)
        {
            if (markerById.TryGetValue(lostObj.Key, out string markerName))   // marker name from the TrackableId
            {
                if (viewsByMarker.TryGetValue(markerName, out IngredientView ingredientView))   // then the ingredient for that marker
                {
                    Hide(ingredientView);
                    markerById.Remove(lostObj.Key);
                }
            }
        }
    }

    private void HandleImage(ARTrackedImage image)
    {
        // only act when the state actually changes (tracked + hidden -> show, lost + showing -> hide)
        // otherwise IngredientAppeared would fire every frame
        if (!viewsByMarker.TryGetValue(image.referenceImage.name, out IngredientView ingredientView))
        {
            Debug.LogWarning($"IngredientView for {image.referenceImage.name} was not found!");
            return;
        }

        bool seen = image.trackingState == TrackingState.Tracking;
        if (seen && ingredientView.IsVisible == false)
        {
            Show(ingredientView, image);
        }
        else if (!seen && ingredientView.IsVisible == true)
        {
            Hide(ingredientView);
        }
    }

    private void Show(IngredientView view, ARTrackedImage image)
    {
        // sit it exactly on its card, show it and tell the listeners
        view.transform.SetParent(image.transform, false);
        view.transform.localPosition = Vector3.zero;
        view.transform.localRotation = Quaternion.identity;
        view.SetVisible(true);
        IngredientAppeared?.Invoke(view);   // only if anyone is listening
    }

    private void Hide(IngredientView view)
    {
        view.transform.SetParent(null);
        view.SetVisible(false);
        IngredientLost?.Invoke(view);
    }
}
