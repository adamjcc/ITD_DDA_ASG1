using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// TASK 9: "Cook the jam" step. Press and HOLD the button for ~3 s while a ring fills.
/// Letting go early pauses the fill (it doesn't reset; kinder on a phone).
///
/// WHERE: GameHUD › SafeArea/StirStation (always on, this script) › Panel (OFF, 'panel')
///   › Ring ('ring', Image Filled Radial 360) and HoldButton.
///
/// HOW THE TOUCH GETS HERE: pointer events BUBBLE UP. Pressing HoldButton sends OnPointerDown to
/// the first parent that implements IPointerDownHandler: this script. Interface methods are public.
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
        held = 0f;
        holding = false;
        if (ring != null) ring.fillAmount = 0f;
        if (panel != null) panel.SetActive(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        holding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        holding = false;
    }

    private void Update()
    {
        if (!holding || panel == null || !panel.activeSelf) return;

        held += Time.deltaTime;
        if (ring != null) ring.fillAmount = held / holdSeconds;   // 0..1

        if (held >= holdSeconds)
        {
            holding = false;   // BEFORE Finish, so the next frame can't finish twice
            Vibrate();
            Finish(1f);
        }
    }

    protected override void Cancel()
    {
        holding = false;
    }

    // A short buzz when the jam is done (phones only; #if keeps the Editor build happy).
    private static void Vibrate()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}
