using UnityEngine;

/// <summary>
/// TASK 9: the shared PARENT of every "do something" step (stir, bake). This base is filled in;
/// you write the two children (HoldToStir, OvenBake).
/// HoldToStir and OvenBake both inherit from it, so the "listen for my action, then report
/// back to the recipe" part is written ONCE, here.
///
/// KEY WORDS
///   abstract class : can't be put on an object by itself; it's a template for children.
///   abstract member: the child MUST fill it in (ActionName, Begin). The compiler checks this.
///   protected      : visible to this class AND its children, hidden from everyone else.
///                    (private would hide Finish from HoldToStir; public would let anyone finish a step.)
///
/// PLACEMENT RULE: the child script lives on an object that's ALWAYS ON. Begin/Finish switch a
/// CHILD panel on and off. A script on a hidden object never runs OnEnable, so it would never
/// hear ActionRequested.
///
/// DON'T FORGET: untick "Auto Complete Actions" on RecipeController once both children work,
/// otherwise the recipe finishes stir/bake instantly by itself.
///
/// FUNCTIONS
///   OnEnable / OnDisable  : RecipeController.ActionRequested += / -= OnActionRequested.
///   OnActionRequested     : the recipe asked for an action; if it's MINE (== ActionName), Begin().
///   Begin  (abstract)     : each child shows its own UI and starts listening for input.
///   Finish (protected)    : the child calls this when done: hide the UI, then tell the recipe the quality.
/// </summary>
public abstract class StepAction : MonoBehaviour
{
    [Tooltip("The panel this action shows while it's running (switched OFF by default).")]
    [SerializeField] protected GameObject panel;

    /// <summary>"stir" or "bake". Must match the "action" text in golden_ball.json.</summary>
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
        // Both children hear EVERY request, so this check keeps "bake" away from the stir panel.
        if (action == ActionName) Begin();
    }

    // Safety net: if the step moved on WITHOUT this action finishing (the "Auto Complete Actions"
    // debug toggle, or a restart), close the panel so it isn't left on screen.
    private void OnStepStarted(int index, RecipeStep step) => Close();

    private void Close()
    {
        if (panel == null || !panel.activeSelf) return;
        panel.SetActive(false);
        Cancel();
    }

    /// <summary>Show this action's UI and get ready for input.</summary>
    protected abstract void Begin();

    /// <summary>Optional: stop whatever the child was doing when the panel is closed early.</summary>
    protected virtual void Cancel() { }

    /// <summary>Call from the child when the player has finished. quality: 0..1.</summary>
    protected void Finish(float quality)
    {
        // CompleteAction ignores calls when it isn't waiting, so a double-tap can't skip a step.
        if (panel != null) panel.SetActive(false);
        if (RecipeController.Instance != null) RecipeController.Instance.CompleteAction(quality);
    }
}
