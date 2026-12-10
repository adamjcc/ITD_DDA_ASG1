using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// TASK 11: every sound in the game goes through here: AudioManager.Play("plop").
/// Nobody else needs an AudioSource or a reference: the static Play finds the one instance.
///
/// WHERE: prefab Assets/_BakeLab/Prefabs/AudioManager.prefab (already made: this script plus two
///        AudioSources, "Sfx" and "Music"). Drag it into BakeLab_Main. Fill the 'sounds' list with
///        your partner's clips (P2b) or Kenney Interface Sounds, using these keys:
///          "scan"   marker found        -> IngredientTracker.IngredientAppeared
///          "plop"   ingredient accepted -> RecipeController.IngredientAdded
///          "nope"   wrong drop          -> BowlDropZone refused branch (call Play directly there)
///          "chime"  step done           -> RecipeController.StepCompleted
///          "ding"   bake done           -> RecipeController.BakeFinished
///          "fanfare" results            -> ResultsPanel.OnEnable (call Play directly)
///        plus a looping music clip on the Music source.
///
/// MUTE: Settings toggles save PlayerPrefs "sfx" and "music" (1 = on, 0 = off). Read them in Awake.
///       (The roadmap's older note says "muted"; use the same keys as SettingToggle.)
///
/// FUNCTIONS
///   Awake          : singleton guard, build the key -> clip Dictionary (Task 2 pattern), read mute prefs.
///   OnEnable/Disable : subscribe the 4 gameplay events to small handlers that call Play(...).
///   Play (static)  : the public door: if (instance == null) return; instance.PlayInternal(key).
///   PlayInternal   : look up the clip; sfx.PlayOneShot(clip). PlayOneShot lets sounds overlap.
///   SetSfx / SetMusic : public, for live toggling from Settings (optional).
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Serializable]
    public class Sound
    {
        public string key;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [SerializeField] private Sound[] sounds;
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioSource music;

    private static AudioManager instance;
    private readonly Dictionary<string, Sound> byKey = new();

    private void Awake()
    {
        // TODO:
        // 1. if (instance != null && instance != this) { Destroy(gameObject); return; }  instance = this;
        // 2. foreach (Sound s in sounds) if (s != null && s.clip != null && !string.IsNullOrEmpty(s.key)) byKey[s.key] = s;
        // 3. sfx.mute   = PlayerPrefs.GetInt("sfx", 1) == 0;
        //    music.mute = PlayerPrefs.GetInt("music", 1) == 0;
        //    (the second argument is the default when the key was never saved: sound ON)
    }

    private void OnDestroy()
    {
        // TODO: if (instance == this) instance = null;
    }

    private void OnEnable()
    {
        // TODO: subscribe, e.g.
        // IngredientTracker.IngredientAppeared += OnAppeared;     // private void OnAppeared(IngredientView v) => Play("scan");
        // RecipeController.IngredientAdded     += OnAdded;        // (string id) => Play("plop")
        // RecipeController.StepCompleted       += OnStepDone;     // (int i) => Play("chime")
        // RecipeController.BakeFinished        += OnBakeDone;     // () => Play("ding")
    }

    private void OnDisable()
    {
        // TODO: the matching -= lines.
    }

    /// <summary>Play a sound by key from anywhere. Silently does nothing if there's no AudioManager.</summary>
    public static void Play(string key)
    {
        // TODO: if (instance == null) return;  instance.PlayInternal(key);
    }

    private void PlayInternal(string key)
    {
        // TODO:
        // if (!byKey.TryGetValue(key, out Sound s)) { Debug.LogWarning("No sound called " + key); return; }
        // sfx.PlayOneShot(s.clip, s.volume);
    }

    public void SetSfx(bool on)
    {
        // TODO (optional): sfx.mute = !on;
    }

    public void SetMusic(bool on)
    {
        // TODO (optional): music.mute = !on;
    }
}
