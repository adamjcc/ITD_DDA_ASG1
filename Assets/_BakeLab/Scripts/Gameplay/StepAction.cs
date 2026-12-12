using UnityEngine;

/// <summary>
/// parent class for the "do something" steps (HoldToStir, OvenBake) so the listen for my action + report back part is only written once
/// children fill in ActionName and Begin, then call Finish(quality) when done
/// the child script has to be on an object thats always on, it only switches its panel on/off
/// (a script on a hidden object never gets OnEnable so it would never hear ActionRequested)
/// </summary>
public abstract class StepAction : MonoBehaviour
{
    [Tooltip("The panel this action shows while it's running (switched OFF by default).")]
    [SerializeField] protected GameObject panel;

    /// <summary>"stir" or "bake", has to match the action in the recipe json</summary>
    protected abstract string ActionName { get; }

    private void OnEnable()
    {
        RecipeController.ActionRequested += OnActionRequested;
        RecipeController.StepStarted += OnStepStarted;
        RecipeController.BakeFinished += Close;
    }

    private void OnDisable()
    {
        RecipeController.ActionRequested -= OnActionRequested;
        RecipeController.StepStarted -= OnStepStarted;
        RecipeController.BakeFinished -= Close;
    }

    private void OnActionRequested(string action)
    {
        // both children hear every request so this stops "bake" opening the stir panel
        if (action == ActionName) Begin();
    }

    // safety net: if the step moved on without this finishing (eg restart) close the panel
    private void OnStepStarted(int index, RecipeStep step) => Close();

    private void Close()
    {
        if (panel == null || !panel.activeSelf) return;
        panel.SetActive(false);
        Cancel();
    }

    /// <summary>show the ui and get ready for input</summary>
    protected abstract void Begin();

    /// <summary>optional, stop whatever the child was doing if the panel closes early</summary>
    protected virtual void Cancel() { }

    /// <summary>child calls this when the player is done, quality is 0..1</summary>
    protected void Finish(float quality)
    {
        // CompleteAction ignores it if its not waiting, so double tapping cant skip a step
        if (panel != null) panel.SetActive(false);
        if (RecipeController.Instance != null) RecipeController.Instance.CompleteAction(quality);
    }
}
