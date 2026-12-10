using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// TASK 9: the "Bake" step. Grab the tray, drop it into the oven (an XR Socket), watch the
/// bar fill, and tap "Take out" while the bar is in the golden zone. Timing = BakeQuality = stars.
///
/// WHERE: already set up in the Worktable prefab:
///   OvenStation           (always on, this script; sits on the oven)
///     ├── Socket          (Sphere Collider trigger + kinematic Rigidbody + XR Socket Interactor,
///     │                    Interaction Layer "Tray" only; 'socket' field)
///     ├── Glow            (Point Light + OvenGlow animation, switched OFF; 'glow' field)
///     └── OvenUI          (world-space canvas, switched OFF; 'panel' field, faces the camera)
///         ├── Bar/Fill    ('bar': Image Type Filled, Horizontal)
///         ├── Bar/Golden  ('goldenZone': the gold strip; its anchors say where "perfect" is)
///         └── TakeOutButton  (On Click -> OvenBake.TakeOut, already wired)
///   tray                  (now grabbable: XR Grab Interactable on Interaction Layers Default + Tray)
///
/// SOCKET BASICS (ITD_05 slides 17–34): a socket is an interactor that "grabs" an interactable
/// that comes into its trigger, snapping it to its Attach Transform. Interaction Layers decide
/// WHO may snap: the socket only accepts "Tray", so ingredient pieces can't be baked by mistake.
///
/// FUNCTIONS
///   ActionName      : return "bake".
///   OnEnable/OnDisable (careful!) : StepAction already has PRIVATE OnEnable/OnDisable. A child can't
///                     add its own with the same name without hiding the parent's. Easiest: subscribe the
///                     socket in Begin() and unsubscribe in OnTrayInserted / TakeOut. (Or ask me about
///                     "protected virtual OnEnable" if you're curious.)
///   Begin           : show the panel (hint text "Put the tray in the oven"), bar at 0, baking = false,
///                     then socket.selectEntered.AddListener(OnTrayInserted).
///   OnTrayInserted  : baking = true, timer = 0, glow on, remove the listener.
///   Update          : while baking, timer += Time.deltaTime; bar.fillAmount = timer / bakeSeconds.
///                     If the bar reaches 1 the tarts burn: keep it at 1 (TakeOut will score it 0.2).
///   TakeOut         : public (button). Only if baking: work out the quality, glow off, Finish(quality).
///   Quality rule    : inside the golden zone -> 1, within 0.1 of it -> 0.5, otherwise -> 0.2.
///                     The zone's edges are goldenZone.anchorMin.x and anchorMax.x (0..1, same scale as fillAmount).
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
        // TODO:
        // timer = 0f; baking = false;
        // if (bar != null) bar.fillAmount = 0f;
        // if (panel != null) panel.SetActive(true);
        // socket.selectEntered.AddListener(OnTrayInserted);
        // Tip: a tray that's ALREADY in the socket won't fire selectEntered again.
        //      if (socket.hasSelection) OnTrayInserted(null);   handles that.
    }

    private void OnTrayInserted(SelectEnterEventArgs args)
    {
        // TODO:
        // socket.selectEntered.RemoveListener(OnTrayInserted);
        // baking = true; timer = 0f;
        // if (glow != null) glow.SetActive(true);
    }

    private void Update()
    {
        // TODO:
        // if (!baking) return;
        // timer += Time.deltaTime;
        // bar.fillAmount = Mathf.Clamp01(timer / bakeSeconds);
    }

    /// <summary>Take out button (On Click). Scores the timing and finishes the step.</summary>
    public void TakeOut()
    {
        // TODO:
        // 1. if (!baking) return;           // pressing it before the tray is in does nothing
        // 2. baking = false;
        // 3. float t = bar.fillAmount, lo = goldenZone.anchorMin.x, hi = goldenZone.anchorMax.x;
        //    float quality = (t >= lo && t <= hi) ? 1f
        //                  : (t >= lo - 0.1f && t <= hi + 0.1f) ? 0.5f
        //                  : 0.2f;
        // 4. if (glow != null) glow.SetActive(false);
        // 5. Toast.Show(quality == 1f ? "Perfectly golden!" : quality == 0.5f ? "Nearly there!" : "Oops, check the timing");
        // 6. Finish(quality);
    }
}
