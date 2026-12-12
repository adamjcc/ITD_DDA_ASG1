using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// cook the jam step: hold the button ~3s while the ring fills, letting go pauses it (doesnt reset, nicer on a phone)
/// pointer events bubble up so pressing HoldButton calls OnPointerDown on this parent script
/// </summary>
public class HoldToStir : StepAction, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image ring;
    [SerializeField] private float holdSeconds = 3f;

    private float held;   // seconds held so far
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
            holding = false;   // before Finish so the next frame cant finish twice
            Vibrate();
            Finish(1f);
        }
    }

    protected override void Cancel()
    {
        holding = false;
    }

    // short buzz when the jam is done, phones only (#if so the editor still builds)
    private static void Vibrate()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}
