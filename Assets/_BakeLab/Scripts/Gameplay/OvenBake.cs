using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// the bake step: drop the tray into the oven (XR socket), watch the bar fill and tap Take out in the golden zone
/// quality: in the golden zone = 1, within 0.1 of it = 0.5, otherwise 0.2 (burnt or raw)
/// the socket listener is added in Begin and removed when the tray goes in cos StepAction already uses OnEnable/OnDisable
/// </summary>
public class OvenBake : StepAction
{
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private Image bar;
    [SerializeField] private RectTransform goldenZone;
    [SerializeField] private GameObject glow;
    [SerializeField] private float bakeSeconds = 8f;

    private float timer;
    private bool baking;

    protected override string ActionName => "bake";

    protected override void Begin()
    {
        timer = 0f;
        baking = false;
        if (bar != null) bar.fillAmount = 0f;
        if (panel != null) panel.SetActive(true);
        Toast.Show("Put the tray in the oven.");

        if (socket == null) return;
        socket.selectEntered.AddListener(OnTrayInserted);
        // a tray thats already in the socket wont fire selectEntered again
        if (socket.hasSelection) OnTrayInserted(null);
    }

    private void OnTrayInserted(SelectEnterEventArgs args)
    {
        if (socket != null) socket.selectEntered.RemoveListener(OnTrayInserted);
        baking = true;
        timer = 0f;
        if (glow != null) glow.SetActive(true);
        Toast.Show("Take it out when the bar is in the gold!");
    }

    private void Update()
    {
        if (!baking) return;
        timer += Time.deltaTime;
        if (bar != null) bar.fillAmount = Mathf.Clamp01(timer / bakeSeconds);   // stays at 1 if left too long
    }

    /// <summary>take out button, scores the timing and finishes the step</summary>
    public void TakeOut()
    {
        if (!baking) return;   // does nothing before the tray is in
        baking = false;

        float t = bar != null ? bar.fillAmount : 0f;
        float lo = goldenZone != null ? goldenZone.anchorMin.x : 0.6f;
        float hi = goldenZone != null ? goldenZone.anchorMax.x : 0.8f;
        float quality = (t >= lo && t <= hi) ? 1f
                      : (t >= lo - 0.1f && t <= hi + 0.1f) ? 0.5f
                      : 0.2f;

        if (glow != null) glow.SetActive(false);
        Toast.Show(quality == 1f ? "Perfectly golden!" : quality == 0.5f ? "Nearly there!" : "Oops, check the timing next time");
        Finish(quality);
    }

    // step ended without TakeOut (eg restart), stop baking quietly
    protected override void Cancel()
    {
        baking = false;
        if (glow != null) glow.SetActive(false);
        if (socket != null) socket.selectEntered.RemoveListener(OnTrayInserted);
    }

    private void OnDestroy()
    {
        if (socket != null) socket.selectEntered.RemoveListener(OnTrayInserted);
    }
}
