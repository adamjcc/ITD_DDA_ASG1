using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// shows one menu page at a time and remembers where you came from so Back works like a phone app
/// </summary>
public class MenuNavigator : MonoBehaviour
{
    // so other scripts (eg databaseScript after login) can reach it without a drag and drop ref
    public static MenuNavigator Instance { get; private set; }

    [Tooltip("Every full-screen page under the Canvas.")]
    [SerializeField] GameObject[] pages;

    [Tooltip("The page shown when the scene starts.")]
    [SerializeField] GameObject startPage;

    [Tooltip("Shown at start instead of the start page when someone is already signed in.")]
    [SerializeField] string homePageName = "MainMenuPage";

    // pages weve left, newest on top. Back pops from here
    readonly Stack<GameObject> history = new Stack<GameObject>();
    GameObject current;

    // the page that was open when we left the scene. static so it survives going to BakeLab_Main and back,
    // that way "back to menu" goes to the main menu and not the login page
    static string lastPageName;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // hide everything then show the first page: the one we left from, else home if signed in, else the start page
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

    // every page change goes thru here so lastPageName is always right
    void SetCurrent(GameObject page)
    {
        current = page;
        current.SetActive(true);
        lastPageName = page.name;
    }

    void OnDestroy()
    {
        // dont leave a dead ref behind when the scene unloads
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>open a page, buttons can call this and pass the page object</summary>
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

    /// <summary>open a page by name eg "MainMenuPage"</summary>
    public void ShowByName(string pageName)
    {
        GameObject page = FindPage(pageName);
        if (page != null) Show(page);
        else Debug.LogWarning("MenuNavigator no page called " + pageName);
    }

    /// <summary>go back to the previous page</summary>
    public void Back()
    {
        if (history.Count > 0)
        {
            current.SetActive(false);
            SetCurrent(history.Pop());
            return;
        }

        // no history when we came back from another scene (eg the AR viewer), so go home instead
        GameObject home = FindPage(homePageName);
        if (home == null || home == current) return;
        current.SetActive(false);
        SetCurrent(home);
    }

    /// <summary>jump to a page and forget the history (eg after signing out)</summary>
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
