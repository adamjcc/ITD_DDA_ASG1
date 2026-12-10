using UnityEngine;

public class Worktable : MonoBehaviour
{
    public static Worktable Current { get; private set; }

    [SerializeField] private Transform bowlPoint;

    // ---------- Task 6 (Part A, row c): what the bowl looks like after each step ----------
    // One object per recipe step, all children of Bowl/Contents and all switched OFF in the prefab.
    // Index 0 = after "Prepare the pineapple" ... index 5 = after "Bake" (put that one on the tray).
    // Put PopIn on each one: it pops automatically when ShowStepResult switches it on.
    [SerializeField] private GameObject[] stepContents;

    // ---------- Task 11 (juice row 7): sparkle burst at the bowl when a step completes ----------
    // Already made and wired: Bowl/Sparkles (Particle System, Play On Awake off).
    [SerializeField] private ParticleSystem sparkles;

    public Transform BowlPoint => bowlPoint;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        // if Current is still this one, set it back to null (statics outlive the scene!)
        if (Current == this)
        {
            Current = null;
        }
    }

    private void OnEnable()
    {
        RecipeController.StepCompleted += ShowStepResult;
        // StepCompleted is Action<int>, and ShowStepResult takes an int, so it fits directly.
    }

    private void OnDisable()
    {
        RecipeController.StepCompleted -= ShowStepResult;
    }

    /// <summary>
    /// Shows the bowl contents for the step that just finished and hides all the others.
    /// </summary>
    public void ShowStepResult(int stepIndex)
    {
        // Sparkle first, so every step sparkles even if it has no bowl contents.
        if (sparkles != null)
        {
            sparkles.Play();
        }

        if (stepContents == null || stepIndex < 0 || stepIndex >= stepContents.Length)
        {
            return;
        }
        for (int i = 0; i < stepContents.Length; i++)
        {
            if (stepContents[i] != null)
            {
                stepContents[i].SetActive(i == stepIndex);
            }
        }
    }
}
