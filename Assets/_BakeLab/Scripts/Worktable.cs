using UnityEngine;

/// <summary>
/// the placed worktable (bowl, tray, oven). shows whats in the bowl after each step and does the sparkle when a step finishes
/// </summary>
public class Worktable : MonoBehaviour
{
    public static Worktable Current { get; private set; }

    [SerializeField] private Transform bowlPoint;

    // one object per step under Bowl/Contents, all off in the prefab. index 0 = after step 1 etc
    // each has PopIn so it pops in when ShowStepResult turns it on
    [SerializeField] private GameObject[] stepContents;

    // sparkle burst at the bowl when a step is done (Bowl/Sparkles, play on awake off)
    [SerializeField] private ParticleSystem sparkles;

    public Transform BowlPoint => bowlPoint;

    private void Awake()
    {
        // only the first table becomes Current. moving the table spawns a 2nd copy for a moment (WorktablePlacer moves the first and destroys the copy)
        if (Current == null) Current = this;
    }

    private void OnDestroy()
    {
        // set Current back to null if its still this one (statics outlive the scene)
        if (Current == this)
        {
            Current = null;
        }
    }

    private void OnEnable()
    {
        RecipeController.StepCompleted += ShowStepResult;
        // StepCompleted is Action<int> and ShowStepResult takes an int so it fits straight in
    }

    private void OnDisable()
    {
        RecipeController.StepCompleted -= ShowStepResult;
    }

    /// <summary>shows the bowl contents for the step that just finished and hides the rest</summary>
    public void ShowStepResult(int stepIndex)
    {
        // sparkle first so every step sparkles even if it has no bowl contents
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
