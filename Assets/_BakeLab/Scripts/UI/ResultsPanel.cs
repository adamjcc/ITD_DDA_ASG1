using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// TASK 8: the end screen. Shows the time and 1-3 stars (popping in one by one), saves the
/// bake through DataManager, and goes back to the menu.
///
/// WHERE: on GameHUD/ResultsPanel, wired: timeLabel (Card/Stats/Time/Value), saveStatusLabel
/// (Card/Tip), titleLabel (Card/Title), filledStars (Card/Stars/Star0..2/Fill, each with PopIn),
/// guestNotice (Card/GuestNotice). The panel is OFF until ShowInState shows it in Results.
///
/// THE KEY IDEA: OnEnable runs exactly when the panel is shown, so all the work happens there.
/// </summary>
public class ResultsPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private TMP_Text saveStatusLabel;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] private GameObject[] filledStars;
    [SerializeField] private GameObject guestNotice;
    [SerializeField] private float starDelay = 0.2f;
    [SerializeField] private string menuSceneName = "BakeLab_UI";

    private void OnEnable()
    {
        RecipeController rc = RecipeController.Instance;
        if (rc == null) return;

        int stars = ScoreCalculator.Stars(rc.ElapsedSeconds, rc.WrongDrops, rc.BakeQuality);
        if (timeLabel != null) timeLabel.text = FormatTime(rc.ElapsedSeconds);
        if (titleLabel != null) titleLabel.text = stars == 3 ? "Golden batch!" : stars == 2 ? "Lovely bake!" : "Nice try!";

        // Hide every star first ("Bake again" reuses this panel), then reveal them one by one.
        foreach (GameObject star in filledStars)
        {
            if (star != null) star.SetActive(false);
        }
        StartCoroutine(RevealStars(stars));

        if (guestNotice != null) guestNotice.SetActive(!DataManager.IsSignedIn);
        AudioManager.Play("fanfare");

        // Finishing a bake unlocks its page in the menu's recipe book (only says so the first time).
        if (RecipeBook.MarkCompleted(rc.RecipeId)) Toast.Show("Unlocked in your recipe book!");
        Save(stars, rc.ElapsedSeconds, rc.WrongDrops);
    }

    // The pause before each star makes it feel earned. PopIn on each star does the bounce.
    private IEnumerator RevealStars(int count)
    {
        for (int i = 0; i < count && i < filledStars.Length; i++)
        {
            yield return new WaitForSeconds(starDelay);
            if (filledStars[i] != null) filledStars[i].SetActive(true);
        }
    }

    // Three cases: guest (not saved), saved, or failed (offline / rules).
    private void Save(int stars, float seconds, int wrongDrops)
    {
        if (!DataManager.IsSignedIn)
        {
            SetStatus("Playing as a guest. Sign in to save your bakes.");
            return;
        }

        // SaveBake fills uid, username, recipeId and completedAt.
        var result = new BakeResult
        {
            stars = stars,
            timeSec = Mathf.RoundToInt(seconds),
            wrongDrops = wrongDrops,
            score = ScoreCalculator.Score(stars, seconds),
            // From the live kitchen, if there was one ("?." = "only if it's not null").
            helpers = KitchenSession.Instance != null ? KitchenSession.Instance.HelperCount : 0,
            kitchenCode = KitchenSession.Instance?.Code ?? "",
        };

        SetStatus("Saving...");
        DataManager.SaveBake(result, ok =>
        {
            // The answer can arrive up to 5 s later, maybe after the player left the scene.
            if (this == null) return;
            SetStatus(ok ? "Saved to your account!" : "Couldn't save. Check your connection.");
        });
    }

    private void SetStatus(string text)
    {
        if (saveStatusLabel != null) saveStatusLabel.text = text;
    }

    /// <summary>Button On Click: back to the menu scene.</summary>
    public void BackToMenu()
    {
        Time.timeScale = 1f;   // in case the game was paused
        SceneManager.LoadScene(menuSceneName);
    }

    // 195 seconds -> "3:15". ":00" pads to two digits, so 65 s is "1:05".
    private static string FormatTime(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return $"{s / 60}:{s % 60:00}";
    }
}
