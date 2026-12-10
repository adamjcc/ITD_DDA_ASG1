using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Makes one Settings switch remember its value between app launches (PlayerPrefs).
///
/// WHERE: in BakeLab_UI, on each SettingsPage "Switch" (the object with the Toggle).
///   Set 'key' in the Inspector: "sfx", "music", "vibrate", "hints" or "arrow".
/// The game reads the same keys: AudioManager ("sfx", "music"), NeededArrow ("arrow"),
/// ScanHint ("hints"). That's how a menu setting reaches the game scene with no references.
/// PlayerPrefs has no bool, so 1 = on and 0 = off.
/// </summary>
[RequireComponent(typeof(Toggle))]
public class SettingToggle : MonoBehaviour
{
    [SerializeField] private string key = "sfx";
    [SerializeField] private bool defaultOn = true;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    private void Start()
    {
        // WithoutNotify: show the saved value without triggering Save.
        toggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(key, defaultOn ? 1 : 0) == 1);
    }

    private void OnEnable()
    {
        toggle.onValueChanged.AddListener(Save);
    }

    private void OnDisable()
    {
        toggle.onValueChanged.RemoveListener(Save);
    }

    private void Save(bool on)
    {
        PlayerPrefs.SetInt(key, on ? 1 : 0);
        PlayerPrefs.Save();
    }
}
