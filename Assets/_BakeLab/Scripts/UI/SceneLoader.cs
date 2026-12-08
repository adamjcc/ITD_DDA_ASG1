using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads another scene from a button. The scene must be in File > Build Profiles > Scene List.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    public void Load(string sceneName)
    {
        Time.timeScale = 1f; // in case we left while paused
        SceneManager.LoadScene(sceneName);
    }
}
