using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// the small round HUD buttons (pause, resume, hint, move table, mute, restart)
/// pause uses Time.timeScale = 0 which freezes anything using deltaTime (timer, WaitForSeconds, anims) but buttons still work
/// its always set back to 1 on resume and when leaving the scene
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

    // say the current steps instruction again as a toast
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

    // next tap on a surface moves the table there and the bake carries on
    // (used to be ARSession.Reset() but that threw away all tracking so the cards had to be found again)
    public void MoveTable()
    {
        WorktablePlacer placer = FindAnyObjectByType<WorktablePlacer>();
        if (placer == null || !placer.StartMove())
        {
            Toast.Show("Place your worktable first.");
            return;
        }
        Toast.Show("Tap a table to move your worktable there.");
    }

    // reload the scene so the timer, recipe and table all start fresh (KitchenSession closes the old kitchen on unload)
    public void Restart()
    {
        SceneLoader.Go(SceneManager.GetActiveScene().name);
    }

    // ---------- mute, one tap off, again on. icon shows the state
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
        if (!AudioManager.Muted) AudioManager.Play("plop");   // little blip so you know sound is back
    }

    private void ShowMuteIcon()
    {
        if (muteIcon != null) muteIcon.sprite = AudioManager.Muted ? soundOffSprite : soundOnSprite;
    }

    // a paused game should never carry into the menu scene
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
