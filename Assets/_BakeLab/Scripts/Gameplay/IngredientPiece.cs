using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))] // adds component to GameObject if doesn't exist
public class IngredientPiece : MonoBehaviour
{
    public static event Action<IngredientPiece> Released;

    public string IngredientId { get; private set; }
    public bool IsHome { get; private set; }

    private Transform homeSave;
    private XRGrabInteractable grab;

    private void Awake()
    {
        // cache the XRGrabInteractable on this object into 'grab'
        grab = gameObject.GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }
    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    public void Setup(string ingredientId, Transform home)
    {
        // store both, then call ReturnHome() so the piece starts on its card
        IngredientId = ingredientId;
        homeSave = home;

        ReturnHome();
    }

    public void ReturnHome()
    {
        // parent to home keeping LOCAL position (which bool?), zero the local position and rotation, IsHome = true
        gameObject.transform.SetParent(homeSave, false);
        gameObject.transform.localPosition = Vector3.zero;
        gameObject.transform.localRotation = Quaternion.identity;
        gameObject.transform.localScale = Vector3.one;
        IsHome = true;
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        // leave the card but stay where you are visually (which bool?), IsHome = false
        gameObject.transform.SetParent(null, true);
        IsHome = false;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        // raise Released for anyone listening (invokes this IngredientPiece)
        Released?.Invoke(this);
    }
}