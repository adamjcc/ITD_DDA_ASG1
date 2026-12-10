using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// TASK 9: "Cook the jam" step. The player presses and HOLDS a button for ~3 s while a ring fills.
/// Letting go early pauses the fill (it doesn't reset; kinder on a phone).
///
/// WHERE: already set up in GameHUD:
///   SafeArea/StirStation        (always on, has this script)       -> the "always-on" object
///     └── Panel                 (switched OFF; 'panel' field)      -> shown by Begin()
///         ├── Ring              (ring_progress, Image Type Filled Radial 360; 'ring' field)
///         └── HoldButton        (the big round button with "Hold to stir")
///
/// HOW THE TOUCH REACHES THIS SCRIPT: pointer events BUBBLE UP the hierarchy. Pressing
/// HoldButton (which has an Image with Raycast Target on) sends OnPointerDown to the
/// first parent that implements IPointerDownHandler: StirStation, this script.
/// The interface methods must be PUBLIC (an interface is a public promise).
///
/// FUNCTIONS
///   ActionName      : return "stir" (matches the JSON).
///   Begin           : reset progress to 0, ring.fillAmount = 0, show the panel.
///   OnPointerDown / OnPointerUp : set 'holding' true / false.
///   Update          : while holding (and the panel is showing), add time, fill the ring; when full -> Finish(1f).
/// Extra juice (Task 11): Handheld.Vibrate() when it completes, or the SpoonStir animation while holding.
/// </summary>
public class HoldToStir : StepAction, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image ring;
    [SerializeField] private float holdSeconds = 3f;

    private float held;      // seconds held so far
    private bool holding;

    protected override string ActionName => "stir";

    protected override void Begin()
    {
        // TODO: held = 0f; holding = false;
        //       if (ring != null) ring.fillAmount = 0f;
        //       if (panel != null) panel.SetActive(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // TODO: holding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // TODO: holding = false;
    }

    private void Update()
    {
        // TODO:
        // 1. if (!holding || panel == null || !panel.activeSelf) return;
        // 2. held += Time.deltaTime;
        // 3. ring.fillAmount = held / holdSeconds;        // 0..1 (floats, so no integer-division trap)
        // 4. if (held >= holdSeconds) { holding = false; Finish(1f); }
        //    Set holding = false BEFORE Finish, so the next frame can't finish twice.
    }
}
