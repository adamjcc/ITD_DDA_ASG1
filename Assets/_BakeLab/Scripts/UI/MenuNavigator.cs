using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows one menu page at a time and remembers where you came from,
/// so Back buttons work like a phone app.
/// Put it on one object in the scene, drag every page into "pages".
/// </summary>
public class MenuNavigator : MonoBehaviour
{
    // Lets other scripts (e.g. databaseScript after a login) reach the navigator
    // without needing a drag-and-drop reference.
    public static MenuNavigator Instance { get; private set; }

    [Tooltip("Every full-screen page under the Canvas.")]
    [SerializeField] GameObject[] pages;

    [Tooltip("The page shown when the scene starts.")]
    [SerializeField] GameObject startPage;

    [Tooltip("Shown at start instead of the start page when someone is already signed in.")]
    [SerializeField] string homePageName = "MainMenuPage";

    // Pages we've left, newest on top. Back() pops from here.
    readonly Stack<GameObject> history = new Stack<GameObject>();
    GameObject current;

    // The page that was open when we left this scene. Static, so it survives loading
    // BakeLab_Main and coming back: "Back to menu" returns to the main menu, not the login page.
    static string lastPageName;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Start clean: hide everything, then show the right first page:
        // the page we left from, else the home page if already signed in, else the start page.
        foreach (GameObject p in pages) p.SetActive(false);
        string resume = lastPageName ?? (DataManager.IsSignedIn ? homePageName : null);
        current = FindPage(resume) ?? startPage;
        if (current != null)
        {
            current.SetActive(true);
            lastPageName = current.name;
        }
    }

    GameObject FindPage(string pageName)
    {
        if (string.IsNullOrEmpty(pageName)) return null;
        foreach (GameObject p in pages)
        {
            if (p != null && p.name == pageName) return p;
        }
        return null;
    }

    // Every page change goes through here, so lastPageName is always right.
    void SetCurrent(GameObject page)
    {
        current = page;
        current.SetActive(true);
        lastPageName = page.name;
    }

    void OnDestroy()
    {
        // Don't leave a dead reference behind when the scene unloads.
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>Open a page. Button OnClick can call this and pass the page object.</summary>
    public void Show(GameObject page)
    {
        if (page == null || page == current) return;

        if (current != null)
        {
            history.Push(current);
            current.SetActive(false);
        }
        SetCurrent(page);
    }

    /// <summary>Open a page by its name, e.g. "MainMenuPage". Handy from code.</summary>
    public void ShowByName(string pageName)
    {
        GameObject page = FindPage(pageName);
        if (page != null) Show(page);
        else Debug.LogWarning("MenuNavigator no page called " + pageName);
    }

    /// <summary>Go back to the previous page.</summary>
    public void Back()
    {
        if (history.Count == 0) return;
        current.SetActive(false);
        SetCurrent(history.Pop());
    }

    /// <summary>Jump to a page and forget the history (e.g. after signing out).</summary>
    public void ShowAndClearHistory(GameObject page)
    {
        history.Clear();
        if (current != null)
        {
            current.SetActive(false);
        }
        SetCurrent(page);
    }
}
