using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// end screen: shows the time, order, best and 1-3 stars popping in, saves the bake and goes back to the menu
/// everything happens in OnEnable cos thats exactly when the panel gets shown
/// </summary>
public class ResultsPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private TMP_Text orderLabel;   // "7/8" right drops out of all drops
    [SerializeField] private TMP_Text bestLabel;   // your best time for this recipe
    [SerializeField] private TMP_Text saveStatusLabel;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] private TMP_Text subtitleLabel;   // thanks the helpers if there were any
    [SerializeField] private GameObject[] filledStars;
    [SerializeField] private GameObject guestNotice;
    [SerializeField] private GameObject voucherNotice;   // gold pill, off at the start
    [SerializeField] private TMP_Text voucherLabel;      // Card/VoucherNotice/Label
    [SerializeField] private float starDelay = 0.2f;
    [SerializeField] private string menuSceneName = "BakeLab_UI";

    private void OnEnable()
    {
        RecipeController rc = RecipeController.Instance;
        if (rc == null) return;

        int stars = ScoreCalculator.Stars(rc.ElapsedSeconds, rc.WrongDrops, rc.BakeQuality);
        if (timeLabel != null) timeLabel.text = FormatTime(rc.ElapsedSeconds);
        if (titleLabel != null) titleLabel.text = stars == 3 ? "Golden batch!" : stars == 2 ? "Lovely bake!" : "Nice try!";
        if (subtitleLabel != null) subtitleLabel.text = Credits();
        ShowOrderAndBest(rc);

        // hide every star first (bake again reuses this panel) then show them one by one
        foreach (GameObject star in filledStars)
        {
            if (star != null) star.SetActive(false);
        }
        StartCoroutine(RevealStars(stars));

        if (guestNotice != null) guestNotice.SetActive(!DataManager.IsSignedIn);
        if (voucherNotice != null) voucherNotice.SetActive(false);
        earnedDollars = 0;
        DataManager.VoucherEarned += OnVoucherEarned;
        AudioManager.Play("fanfare");

        // finishing a bake unlocks its page in the recipe book, toast only the first time
        if (RecipeBook.MarkCompleted(rc.RecipeId)) Toast.Show("Unlocked in your recipe book!");
        Save(stars, rc.ElapsedSeconds, rc.WrongDrops);
    }

    // right order = all the ingredients the recipe needed + any wrong drops on the way
    // best = fastest time for this recipe incl this bake, guests dont have one
    private void ShowOrderAndBest(RecipeController rc)
    {
        int right = 0;
        foreach (RecipeStep step in rc.CurrentRecipe.steps)
        {
            if (step.ingredients != null) right += step.ingredients.Length;
        }
        if (orderLabel != null) orderLabel.text = right + "/" + (right + rc.WrongDrops);

        if (bestLabel == null) return;
        bestLabel.text = FormatTime(rc.ElapsedSeconds);
        DataManager.LoadMyBest(rc.RecipeId, best =>
        {
            if (this == null || best == null) return;
            if (best.bestTimeSec < rc.ElapsedSeconds) bestLabel.text = FormatTime(best.bestTimeSec);
        });
    }

    private void OnDisable()
    {
        DataManager.VoucherEarned -= OnVoucherEarned;
    }

    // vouchers get saved right after the bake ($5 first finish, $3 first 3 stars)
    // both can come in for one bake so the pill adds them up
    private int earnedDollars;
    private void OnVoucherEarned(Voucher voucher)
    {
        earnedDollars += voucher.value;
        if (voucherNotice != null) voucherNotice.SetActive(true);
        if (voucherLabel != null) voucherLabel.text = "You earned $" + earnedDollars + " in KELE vouchers! See Profile";
        Toast.Show("New " + voucher.title + "!");
        AudioManager.Play("chime");
    }

    // "Baked with amy and ben. Thanks, helpers!" if friends joined the live kitchen
    private static string Credits()
    {
        KitchenSession kitchen = KitchenSession.Instance;
        if (kitchen == null || kitchen.HelperNames.Count == 0)
        {
            return $"Your {RecipeChoice.ShortNameOf(RecipeChoice.Current)} are out of the oven.";
        }

        var names = new System.Collections.Generic.List<string>();
        foreach (string name in kitchen.HelperNames) names.Add(name);
        string list = names.Count == 1 ? names[0]
            : string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
        return "Baked with <b><noparse>" + list + "</noparse></b>. Thanks, " + (names.Count == 1 ? "helper!" : "helpers!");
    }

    // small pause before each star, PopIn does the bounce
    private IEnumerator RevealStars(int count)
    {
        for (int i = 0; i < count && i < filledStars.Length; i++)
        {
            yield return new WaitForSeconds(starDelay);
            if (filledStars[i] != null) filledStars[i].SetActive(true);
        }
    }

    // 3 cases: guest (not saved), saved, or failed (offline/rules)
    private void Save(int stars, float seconds, int wrongDrops)
    {
        if (!DataManager.IsSignedIn)
        {
            SetStatus("Playing as a guest. Sign in to save your bakes.");
            return;
        }

        // SaveBake fills in uid, username, recipeId and completedAt
        var result = new BakeResult
        {
            stars = stars,
            timeSec = Mathf.RoundToInt(seconds),
            wrongDrops = wrongDrops,
            score = ScoreCalculator.Score(stars, seconds),
            // from the live kitchen if there was one
            helpers = KitchenSession.Instance != null ? KitchenSession.Instance.HelperCount : 0,
            kitchenCode = KitchenSession.Instance?.Code ?? "",
        };

        SetStatus("Saving...");
        DataManager.SaveBake(result, ok =>
        {
            // answer can come up to 5s later, player mightve left the scene by then
            if (this == null) return;
            SetStatus(ok ? "Saved to your account!" : "Couldn't save. Check your connection.");
        });
    }

    private void SetStatus(string text)
    {
        if (saveStatusLabel != null) saveStatusLabel.text = text;
    }

    /// <summary>button: back to the menu scene</summary>
    public void BackToMenu()
    {
        SceneLoader.Go(menuSceneName);
    }

    // 195 -> "3:15", the :00 pads it so 65s is "1:05"
    private static string FormatTime(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return $"{s / 60}:{s % 60:00}";
    }
}
