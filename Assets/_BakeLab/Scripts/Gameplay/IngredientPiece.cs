using System;
using System.Collections;   // Task 6: needed for IEnumerator (coroutines)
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

    [Tooltip("How long the glide-and-shrink into the bowl takes.")]
    [SerializeField] private float intoBowlSeconds = 0.3f;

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

    // called by BowlDropZone when the recipe accepts this piece (before ReturnHome: coroutines need an active object)
    public void PlayIntoBowl(Transform bowlPoint)
    {
        StartCoroutine(IntoBowlRoutine(bowlPoint));
    }

    // glide into the bowl while shrinking to nothing, then go back to the card to be reused
    // (startScale, not Vector3.one: while dragged the piece has no parent, so its scale is about 0.14)
    private IEnumerator IntoBowlRoutine(Transform bowlPoint)
    {
        grab.enabled = false;            // nobody can grab it mid-animation
        Vector3 start = transform.position;
        Vector3 startScale = transform.localScale;
        float t = 0f;
        while (t < intoBowlSeconds)
        {
            t += Time.deltaTime;
            float k = t / intoBowlSeconds;                                // 0 -> 1
            transform.position = Vector3.Lerp(start, bowlPoint.position, k);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, k);
            yield return null;                                            // next frame
        }
        grab.enabled = true;
        ReturnHome();
    }
}