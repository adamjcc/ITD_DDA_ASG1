using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// TASK 8 (+ U2 step 5): the end screen. Shows the time and 1–3 stars (popping in one by one),
/// saves the bake through your partner's DataManager, and goes back to the menu.
///
/// WHERE: already added on GameHUD/ResultsPanel and wired:
///   timeLabel       -> Card/Stats/Time/Value       ("3:15")
///   saveStatusLabel -> Card/Tip                    ("Saved to your account!" etc.)
///   titleLabel      -> Card/Title                  (optional: "Golden batch!" / "Nice try!")
///   filledStars     -> Card/Stars/Star0..2/Fill    (switched OFF; each has PopIn)
///   guestNotice     -> Card/GuestNotice            (U2: only on for guests)
/// The panel is switched OFF until ShowInState turns it on in the Results state.
///
/// THE KEY IDEA: OnEnable runs EXACTLY when the panel is shown, so do all the work there.
/// No need to listen for BakeFinished here: GameManager already did, and ShowInState reacted.
///
/// SAVING: BakeResult (Data/FirebaseData.cs) + DataManager.SaveBake(result, ok => ...).
/// Both exist now. SaveBake answers false until you write it, so you'll see "Couldn't save" until then.
///
/// FUNCTIONS
///   OnEnable    : read the run's numbers from RecipeController, fill the labels, start RevealStars, Save.
///   RevealStars : coroutine: switch the filled stars on one at a time, 0.2 s apart (PopIn does the bounce).
///   Save        : the three-case save message (offline / saved / failed).
///   BackToMenu  : public, for a button's On Click: load the menu scene.
///   FormatTime  : helper: 195 seconds -> "3:15".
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
        // TODO:
        // 1. RecipeController rc = RecipeController.Instance;  if (rc == null) return;
        // 2. int stars = ScoreCalculator.Stars(rc.ElapsedSeconds, rc.WrongDrops, rc.BakeQuality);
        // 3. timeLabel.text = FormatTime(rc.ElapsedSeconds);
        //    (optional) titleLabel.text = stars == 3 ? "Golden batch!" : stars == 2 ? "Lovely tarts!" : "Nice try!";
        // 4. Hide every filled star first (foreach ... SetActive(false)), THEN StartCoroutine(RevealStars(stars));
        //    Hiding first matters for "Bake again" in the same session.
        // 5. Guests: if (guestNotice != null) guestNotice.SetActive(!DataManager.IsSignedIn);
        // 6. Save(stars, rc.ElapsedSeconds);
    }

    private IEnumerator RevealStars(int count)
    {
        // TODO:
        // for (int i = 0; i < count && i < filledStars.Length; i++)
        // {
        //     yield return new WaitForSeconds(starDelay);   // the pause makes each star feel earned
        //     filledStars[i].SetActive(true);                // PopIn on the star plays the bounce
        // }
        // Note: WaitForSeconds stops if Time.timeScale is 0 (paused). That's fine here.
        yield break; // delete once written
    }

    private void Save(int stars, float seconds)
    {
        // TODO:
        // Case 1, guest (not signed in), including BakeLab_Main played on its own:
        //     if (!DataManager.IsSignedIn) { saveStatusLabel.text = "Playing as a guest. Sign in to save your bakes."; return; }
        // Otherwise build the result. You fill these 4; SaveBake fills uid, username, recipeId, completedAt:
        //     RecipeController rc = RecipeController.Instance;
        //     BakeResult result = new BakeResult {
        //         stars = stars, timeSec = Mathf.RoundToInt(seconds),
        //         wrongDrops = rc.WrongDrops, score = ScoreCalculator.Score(stars, seconds) };
        //     saveStatusLabel.text = "Saving...";
        //     DataManager.SaveBake(result, ok =>
        //     {
        //         // Case 2 / Case 3. The callback may arrive up to 5 s later:
        //         // check 'this == null' first (the player may already have left the scene).
        //         if (this == null) return;
        //         saveStatusLabel.text = ok ? "Saved to your account!" : "Couldn't save. Check your connection.";
        //     });
    }

    /// <summary>Button On Click: back to the menu scene.</summary>
    public void BackToMenu()
    {
        // TODO: Time.timeScale = 1f;   (in case the game was paused)
        //       SceneManager.LoadScene(menuSceneName);
        // (MenuButton is currently wired to SceneLoader.Load("BakeLab_UI"), which does the same.
        //  Point it here instead if you want this script to own it; either is fine.)
    }

    private static string FormatTime(float seconds)
    {
        // TODO: int s = Mathf.FloorToInt(seconds);  return $"{s / 60}:{s % 60:00}";
        // ":00" pads to two digits, so 65 seconds is "1:05", not "1:5".
        return "0:00";
    }
}
