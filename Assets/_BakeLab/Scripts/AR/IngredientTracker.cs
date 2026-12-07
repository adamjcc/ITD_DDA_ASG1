using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class IngredientTracker : MonoBehaviour
{
    public static event Action<IngredientView> IngredientAppeared;
    public static event Action<IngredientView> IngredientLost;


    [SerializeField] private ARTrackedImageManager manager;
    [SerializeField] private IngredientDefinition[] ingredients;

    // "AR sees an image called butter. Which object do I show?"
    private readonly Dictionary<string, IngredientView> viewsByMarker = new(); // readonly = can add values, but variables only point to this dictionary!

    // "AR says trackable #A7F3 was removed. Which ingredient was that?"
    private readonly Dictionary<TrackableId, string> markerById = new();


    private void Awake()
    {
        // For each definition: Instantiate its prefab, get its IngredientView,
        // call Init(def) and SetVisible(false), then store it in viewsByMarker under def.markerName.
        // Warn (Debug.LogWarning) if a prefab has no IngredientView.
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
        Debug.Log(viewsByMarker.Count);
    }

    private void OnEnable()
    {
        if (manager != null)
        {
            // subscribe OnTrackablesChanged to manager.trackablesChanged
            manager.trackablesChanged.AddListener(OnTrackablesChanged);
        }
    }
    private void OnDisable()
    {
        if (manager != null)
        {
            // unsubscribe the same method
            manager.trackablesChanged.RemoveListener(OnTrackablesChanged);
        }
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // added:   remember markerById[image.trackableId] = image.referenceImage.name, then HandleImage(image)
        foreach (ARTrackedImage trackedImage in args.added)
        {
            markerById[trackedImage.trackableId] = trackedImage.referenceImage.name;
            HandleImage(trackedImage);
        }
        // updated: HandleImage(image)
        foreach (ARTrackedImage trackedImage in args.updated)
        {
            HandleImage(trackedImage);
        }
        // removed: look up the marker name by the pair's Key (the TrackableId), then Hide that view
        foreach (KeyValuePair<TrackableId, ARTrackedImage> lostObj in args.removed)
        {
            if (markerById.TryGetValue(lostObj.Key, out string markerName)) // find out markerName from TrackableId
            {
                if (viewsByMarker.TryGetValue(markerName, out IngredientView ingredientView)) // find out component from markerName received
                {
                    Hide(ingredientView);
                    markerById.Remove(lostObj.Key);
                }
            }
        }
    }

    private void HandleImage(ARTrackedImage image)
    {
        // 1. TryGetValue the view by image.referenceImage.name. If not found, LogWarning and return.
        // 2. bool seen = image.trackingState == TrackingState.Tracking;
        // 3. If seen and the view is NOT visible: Show(view, image)
        //    If not seen and the view IS visible: Hide(view)
        //    Otherwise: do nothing (this is the change detection)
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
        // SetParent to image.transform with worldPositionStays = false, SetVisible(true),
        // then raise IngredientAppeared (use ?.Invoke)
        view.transform.SetParent(image.transform, false);
        view.transform.localPosition = Vector3.zero;
        view.transform.localRotation = Quaternion.identity;
        view.SetVisible(true);
        IngredientAppeared?.Invoke(view); // "?." - only called if there are listeners (!null)
    }

    private void Hide(IngredientView view)
    {
        // SetParent(null), SetVisible(false), then raise IngredientLost
        view.transform.SetParent(null);
        view.SetVisible(false);
        IngredientLost?.Invoke(view);
    }
}
