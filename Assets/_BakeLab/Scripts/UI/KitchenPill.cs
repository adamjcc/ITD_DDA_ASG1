using TMPro;
using UnityEngine;

/// <summary>
/// The little pill on the game HUD: "Kitchen K7QM · 2 helpers". Hidden until a kitchen exists.
///
/// WHERE: GameHUD › SafeArea › KitchenPill (this script, always on) › Box (the visible pill, OFF)
///   › Label. It only listens to KitchenSession.Changed, so it never talks to Firebase itself.
/// </summary>
public class KitchenPill : MonoBehaviour
{
    [SerializeField] private GameObject box;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        KitchenSession.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        KitchenSession.Changed -= Refresh;
    }

    private void Refresh()
    {
        KitchenSession kitchen = KitchenSession.Instance;
        bool show = kitchen != null && kitchen.Code != null;
        if (box != null && box.activeSelf != show) box.SetActive(show);
        if (!show || label == null) return;

        int n = kitchen.HelperCount;
        // The code is what friends type, so it stands out in bold orange (PrimaryDeep).
        label.text = "Kitchen <b><color=#B65A17>" + kitchen.Code + "</color></b> · " + n + (n == 1 ? " helper" : " helpers");
    }
}
