using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// TASK 11: every sound in the game goes through here: AudioManager.Play("plop").
/// Nobody else needs an AudioSource or a reference: the static Play finds the one instance.
///
/// WHERE: Prefabs/AudioManager.prefab (this script + "Sfx" and "Music" AudioSources), in BakeLab_Main.
/// Keys used by the game:
///   "scan"    marker found        (IngredientTracker.IngredientAppeared, here)
///   "plop"    ingredient accepted (RecipeController.IngredientAdded, here)
///   "nope"    wrong drop          (BowlDropZone / IngredientView call Play directly)
///   "chime"   step done           (RecipeController.StepCompleted, here)
///   "ding"    bake done           (RecipeController.BakeFinished, here)
///   "fanfare" results             (ResultsPanel calls Play directly)
/// plus a looping clip on the Music source. The clips in Audio/Sfx were generated for this game.
///
/// MUTE: the speaker button on the game HUD calls ToggleMute. The choice is saved in PlayerPrefs
/// ("muted", 1 = muted) so it's remembered next time. PlayerPrefs has no bool, so we store 1 or 0.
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
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // key -> sound, so Play is one dictionary lookup (same pattern as the ingredients in Task 2).
        if (sounds != null)
        {
            foreach (Sound s in sounds)
            {
                if (s != null && s.clip != null && !string.IsNullOrEmpty(s.key)) byKey[s.key] = s;
            }
        }

        ApplyMute();
    }

    /// <summary>True when the player turned sound off (remembered between launches).</summary>
    public static bool Muted => PlayerPrefs.GetInt("muted", 0) == 1;   // 0 = default: sound ON

    /// <summary>Speaker button: flip sound on/off for both effects and music.</summary>
    public static void ToggleMute()
    {
        PlayerPrefs.SetInt("muted", Muted ? 0 : 1);
        PlayerPrefs.Save();
        if (instance != null) instance.ApplyMute();
    }

    private void ApplyMute()
    {
        if (sfx != null) sfx.mute = Muted;
        if (music != null) music.mute = Muted;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void OnEnable()
    {
        IngredientTracker.IngredientAppeared += OnAppeared;
        RecipeController.IngredientAdded += OnAdded;
        RecipeController.StepCompleted += OnStepDone;
        RecipeController.BakeFinished += OnBakeDone;
    }

    private void OnDisable()
    {
        IngredientTracker.IngredientAppeared -= OnAppeared;
        RecipeController.IngredientAdded -= OnAdded;
        RecipeController.StepCompleted -= OnStepDone;
        RecipeController.BakeFinished -= OnBakeDone;
    }

    private void OnAppeared(IngredientView view) => Play("scan");
    private void OnAdded(string id) => Play("plop");
    private void OnStepDone(int index) => Play("chime");
    private void OnBakeDone() => Play("ding");

    /// <summary>Play a sound by key from anywhere. Does nothing if there's no AudioManager.</summary>
    public static void Play(string key)
    {
        if (instance == null) return;
        instance.PlayInternal(key);
    }

    // PlayOneShot lets sounds overlap (a plop and a chime at the same moment).
    private void PlayInternal(string key)
    {
        if (sfx == null) return;
        if (!byKey.TryGetValue(key, out Sound s))
        {
            Debug.LogWarning("No sound called " + key);
            return;
        }
        sfx.PlayOneShot(s.clip, s.volume);
    }
}
