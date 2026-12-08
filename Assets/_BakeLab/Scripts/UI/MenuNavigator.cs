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

    // Pages we've left, newest on top. Back() pops from here.
    readonly Stack<GameObject> history = new Stack<GameObject>();
    GameObject current;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Start clean: hide everything, then show the first page.
        foreach (GameObject p in pages) p.SetActive(false);
        current = startPage;
        if (current != null) current.SetActive(true);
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
        current = page;
        current.SetActive(true);
    }

    /// <summary>Open a page by its name, e.g. "MainMenuPage". Handy from code.</summary>
    public void ShowByName(string pageName)
    {
        foreach (GameObject p in pages)
        {
            if (p.name == pageName)
            {
                Show(p); return;
            }
        }
        Debug.LogWarning("MenuNavigator no page called " + pageName);
    }

    /// <summary>Go back to the previous page.</summary>
    public void Back()
    {
        if (history.Count == 0) return;
        current.SetActive(false);
        current = history.Pop();
        current.SetActive(true);
    }

    /// <summary>Jump to a page and forget the history (e.g. after signing out).</summary>
    public void ShowAndClearHistory(GameObject page)
    {
        history.Clear();
        if (current != null)
        {
            current.SetActive(false);
        }

        current = page;
        current.SetActive(true);
    }
}
