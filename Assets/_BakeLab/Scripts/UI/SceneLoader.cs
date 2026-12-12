using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// every scene change goes thru Go() so they all act the same
/// it restarts XR each time so every AR scene gets a fresh session, without it the 2nd AR scene in one run had a black camera
/// (in the editor the XR simulation room got unloaded with the old scene)
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // for buttons in the inspector
    public void Load(string sceneName)
    {
        Go(sceneName);
    }

    public static void Go(string sceneName)
    {
        Time.timeScale = 1f;   // in case we left while paused

        LoaderUtility.Deinitialize();
        LoaderUtility.Initialize();

        SceneManager.LoadScene(sceneName);
    }
}
