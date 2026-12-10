using System.Collections;
using UnityEngine;

/// <summary>
/// TASK 6 PART B (juice): a reusable "pop" animation. Whenever this object switches ON,
/// it grows from 0 to slightly too big, then settles at its normal size.
///
/// WHERE: on each ingredient prefab ROOT (pops when its marker is found), on each object
/// under Bowl/Contents (pops when the step result appears), and later on toasts and stars (Task 11).
/// No code calls it: just add the component. OnEnable does the rest.
///
/// KEY TOOLS
///   - Coroutine: IEnumerator + "yield return null" = "carry on next frame". It animates
///     over time WITHOUT freezing the game. Start it with StartCoroutine(Pop()).
///   - AnimationCurve: reshapes 0..1 time into a value. The default curve below goes
///     0 -> 1.15 (overshoot) -> 1, which reads as "bouncy". Edit it in the Inspector.
///
/// FUNCTIONS
///   Awake    : remember the size the object was given in the prefab (its "full" scale).
///   OnEnable : runs every time the object is switched on, so start the pop here.
///   Pop      : the coroutine that changes the scale every frame.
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
        // Awake runs once, BEFORE the first OnEnable, so it always saves the real prefab size
        // (not a half-popped one).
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
            transform.localScale = fullScale * curve.Evaluate(t / duration); // t / duration goes 0..1
            yield return null; // wait one frame
        }
        transform.localScale = fullScale;   // finish EXACTLY at full size (the loop may stop at 0.98)
    }
}
