using TMPro;
using UnityEngine;

/// <summary>
/// little pill on the game HUD "Kitchen K7QM · 2 helpers", hidden until theres a kitchen
/// only listens to KitchenSession.Changed, never talks to firebase itself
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
        // the code is what friends type so its bold orange
        label.text = "Kitchen <b><color=#B65A17>" + kitchen.Code + "</color></b> · " + n + (n == 1 ? " helper" : " helpers");
    }
}
