using System.Collections;
using UnityEngine;

/// <summary>
/// little pop animation, whenever the object turns on it grows from 0 to a bit too big then settles
/// no code calls it, just add the component (used on ingredients, bowl contents, tray pieces, stars)
/// the curve does 0 -> 1.15 -> 1 which is what makes it look bouncy
/// </summary>
public class PopIn : MonoBehaviour
{
    [Tooltip("How long the pop takes, in seconds.")]
    [SerializeField] private float duration = 0.25f;

    [Tooltip("Scale multiplier over time (0..1). Overshoots past 1, then settles.")]
    [SerializeField]
    private AnimationCurve curve =
        new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.7f, 1.15f), new Keyframe(1f, 1f));

    private Vector3 fullScale;

    private void Awake()
    {
        // Awake runs once before the first OnEnable so this always saves the real prefab size, not a half popped one
        fullScale = transform.localScale;
    }

    private void OnEnable()
    {
        StartCoroutine(Pop());
    }

    private IEnumerator Pop()
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.localScale = fullScale * curve.Evaluate(t / duration);   // goes 0..1
            yield return null;   // wait a frame
        }
        transform.localScale = fullScale;   // end exactly at full size, the loop might stop at 0.98
    }
}
