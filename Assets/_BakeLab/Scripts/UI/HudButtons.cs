using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// The small round HUD buttons, wired on the GameHUD prefab:
///   TopBar/PauseButton -> Pause, PauseCard/Card/ResumeButton -> Resume,
///   HintButton -> Hint, ResetViewButton -> ResetView, TopBar/MuteButton -> ToggleMute.
///   (PauseCard/Card/MenuButton uses SceneLoader.Load("BakeLab_UI").)
///
/// Time.timeScale = 0 freezes everything that uses Time.deltaTime (the timer, WaitForSeconds,
/// animations). UI buttons still work. It's always set back to 1 on resume and when leaving.
/// </summary>
public class HudButtons : MonoBehaviour
{
    [SerializeField] private GameObject pauseCard;

    public void Pause()
    {
        Time.timeScale = 0f;
        if (pauseCard != null) pauseCard.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (pauseCard != null) pauseCard.SetActive(false);
    }

    // Repeat the current step's instruction as a toast.
    public void Hint()
    {
        RecipeController rc = RecipeController.Instance;
        if (rc == null || rc.CurrentStep == null)
        {
            Toast.Show("Place your worktable first.");
            return;
        }
        Toast.Show(rc.CurrentStep.instruction);
    }

    // Restart plane tracking (the "my table is in the wrong place" fix). The worktable stays put.
    public void ResetView()
    {
        ARSession session = FindAnyObjectByType<ARSession>();
        if (session != null) session.Reset();
        Toast.Show("Scanning again...");
    }

    // ---- Mute (MuteButton, top bar): one tap = sound off, again = on. The icon shows the state.
    [SerializeField] private UnityEngine.UI.Image muteIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private void Start()
    {
        ShowMuteIcon();
    }

    public void ToggleMute()
    {
        AudioManager.ToggleMute();
        ShowMuteIcon();
        if (!AudioManager.Muted) AudioManager.Play("plop");   // a little "sound is back" blip
    }

    private void ShowMuteIcon()
    {
        if (muteIcon != null) muteIcon.sprite = AudioManager.Muted ? soundOffSprite : soundOnSprite;
    }

    // Safety: a paused game must never leak into the menu scene.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
