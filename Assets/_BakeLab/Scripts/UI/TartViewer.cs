using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;   // ObjectSpawner
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;   // ARInteractorSpawnTrigger

/// <summary>
/// the "see it in AR" scene from the recipe book. tap a table to place a big ball (or tart, whichever recipe you were reading),
/// spin it with your finger, read how its made, or eat it in 3 bites then place another
/// spawning uses the XRI ObjectSpawner like WorktablePlacer, we just listen for what it spawns
/// </summary>
public class TartViewer : MonoBehaviour
{
    [Header("AR")]
    [SerializeField] private ObjectSpawner spawner;
    [SerializeField] private ARInteractorSpawnTrigger spawnTrigger;
    [SerializeField] private ARPlaneManager planeManager;

    [Header("HUD")]
    [SerializeField] private GameObject placeHint;   // "Tap a table" card, shown until one is placed
    [SerializeField] private GameObject ballButtons;   // About + Eat, shown while one is on the table
    [SerializeField] private GameObject infoSheet;   // "How its made" sheet, off at start
    [SerializeField] private TMP_Text infoBody;
    // "Take a bite" -> "Another bite" -> "Last bite"
    [SerializeField] private TMP_Text eatLabel;
    [SerializeField] private TMP_Text chipLabel;   // "Your pineapple ball" / "Your pineapple tart"
    [SerializeField] private TMP_Text hintTitle;   // "Place your pineapple ball"
    [SerializeField] private Color headingColor = new Color32(0xB6, 0x5A, 0x17, 0xFF);   // PrimaryDeep

    [Header("Eating")]
    [SerializeField] private int bites = 3;
    [SerializeField] private string menuSceneName = "BakeLab_UI";

    private GameObject ball;
    private int bitesTaken;
    private bool eating;   // stops double taps while a bite is animating

    private void OnEnable()
    {
        spawner.objectSpawned += OnObjectSpawned;
    }

    private void OnDisable()
    {
        spawner.objectSpawned -= OnObjectSpawned;
    }

    private void Start()
    {
        // show the recipe you were reading in the book, the spawners list is [ball, tart] same order as RecipeChoice.All
        string recipeId = RecipeChoice.Current;
        spawner.spawnOptionIndex = RecipeChoice.IsTarts ? 1 : 0;
        string one = RecipeChoice.OneOf(recipeId);
        if (chipLabel != null) chipLabel.text = "Your " + one;
        if (hintTitle != null) hintTitle.text = "Place your " + one;

        // the sheet uses the recipe books sections so its the same text as the book
        RecipeBook.BookData book = RecipeBook.Load();
        RecipeBook.BookEntry entry = null;
        if (book != null && book.entries != null)
        {
            entry = System.Array.Find(book.entries, e => e.id == recipeId);
        }
        if (infoBody != null && entry != null)
        {
            infoBody.text = RecipeBook.Compose(entry.sections, headingColor);
        }

        infoSheet.SetActive(false);
        ShowPlacing();
    }

    private void OnObjectSpawned(GameObject spawned)
    {
        // one at a time, if one is already out (shouldnt happen since spawning is off) get rid of the new one
        if (ball != null)
        {
            Destroy(spawned);
            return;
        }

        ball = spawned;
        bitesTaken = 0;
        spawnTrigger.enabled = false;
        SetPlanesVisible(false);
        placeHint.SetActive(false);
        ballButtons.SetActive(true);
        UpdateEatLabel();
        AudioManager.Play("plop");
        Toast.Show("Fresh out of the oven! Drag to turn it.");
    }

    // ---------- buttons

    /// <summary>About button, show/hide the how its made sheet</summary>
    public void ToggleInfo()
    {
        infoSheet.SetActive(!infoSheet.activeSelf);
        AudioManager.Play("plop");
    }

    /// <summary>Eat button, one bite per tap. last bite finishes it so you can place another</summary>
    public void Bite()
    {
        if (ball == null || eating) return;
        StartCoroutine(BiteRoutine());
    }

    /// <summary>Back button, goes back to the menu (MenuNavigator reopens the recipe book)</summary>
    public void Back()
    {
        SceneLoader.Go(menuSceneName);
    }

    // ---------- eating

    private IEnumerator BiteRoutine()
    {
        eating = true;
        bitesTaken++;
        AudioManager.Play("ding");

        // each bite shrinks it a bit with a quick squash, the last one shrinks it away
        Transform t = ball.transform;
        Vector3 from = t.localScale;
        bool last = bitesTaken >= bites;
        Vector3 to = last ? Vector3.zero : from * 0.75f;
        const float time = 0.25f;
        for (float e = 0; e < time; e += Time.deltaTime)
        {
            float k = e / time;
            float squash = 1f + Mathf.Sin(k * Mathf.PI) * 0.15f;
            t.localScale = Vector3.Lerp(from, to, k) * squash;
            yield return null;
        }
        t.localScale = to;

        if (last)
        {
            Destroy(ball);
            ball = null;
            Toast.Show("Yum! Tap the table to place another.");
            AudioManager.Play("chime");
            ShowPlacing();
        }
        else
        {
            UpdateEatLabel();
        }
        eating = false;
    }

    private void UpdateEatLabel()
    {
        if (eatLabel == null) return;
        int left = bites - bitesTaken;
        eatLabel.text = bitesTaken == 0 ? "Take a bite" : left == 1 ? "Last bite" : "Another bite";
    }

    // ---------- placing

    private void ShowPlacing()
    {
        ballButtons.SetActive(false);
        placeHint.SetActive(true);
        SetPlanesVisible(true);
        spawnTrigger.enabled = true;
    }

    private void SetPlanesVisible(bool visible)
    {
        // hide the plane dots while its out so it looks clean, bring them back to place another
        planeManager.enabled = visible;
        foreach (ARPlane plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(visible);
        }
    }
}
