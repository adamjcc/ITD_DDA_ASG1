using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// every sound goes thru here, eg AudioManager.Play("plop"), so nothing else needs an AudioSource
/// keys: scan (marker found), plop (ingredient in), nope (wrong drop), chime (step done), ding (bake done), fanfare (results)
/// mute is saved in PlayerPrefs "muted" as 1/0 since PlayerPrefs has no bool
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

        // key -> sound so Play is just one lookup
        if (sounds != null)
        {
            foreach (Sound s in sounds)
            {
                if (s != null && s.clip != null && !string.IsNullOrEmpty(s.key)) byKey[s.key] = s;
            }
        }

        ApplyMute();
    }

    /// <summary>true if the player turned sound off (remembered between launches)</summary>
    public static bool Muted => PlayerPrefs.GetInt("muted", 0) == 1;   // 0 = default, sound on

    /// <summary>speaker button, turns the sfx on/off</summary>
    public static void ToggleMute()
    {
        PlayerPrefs.SetInt("muted", Muted ? 0 : 1);
        PlayerPrefs.Save();
        if (instance != null) instance.ApplyMute();
    }

    private void ApplyMute()
    {
        if (sfx != null) sfx.mute = Muted;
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

    /// <summary>play a sound by key from anywhere, does nothing if theres no AudioManager</summary>
    public static void Play(string key)
    {
        if (instance == null) return;
        instance.PlayInternal(key);
    }

    // PlayOneShot so sounds can overlap (plop + chime at the same time)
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
