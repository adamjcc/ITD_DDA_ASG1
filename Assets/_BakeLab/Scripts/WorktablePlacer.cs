using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;   // ObjectSpawner
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;   // ARInteractorSpawnTrigger

/// <summary>
/// places the worktable where the player taps a plane (XRI ObjectSpawner) and handles moving it later
/// </summary>
public class WorktablePlacer : MonoBehaviour
{
    public static event Action<Worktable> WorktablePlaced;

    [SerializeField] private ObjectSpawner spawner;
    [SerializeField] private ARInteractorSpawnTrigger spawnTrigger;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject placeHint;

    private Worktable placed;   // the table in use, while moving a new tap only moves this one

    // ObjectSpawner places the table where the player taps, we listen for it
    private void OnEnable()
    {
        spawner.objectSpawned += OnObjectSpawned;
    }
    private void OnDisable()
    {
        spawner.objectSpawned -= OnObjectSpawned;
    }

    private void OnObjectSpawned(GameObject spawned)
    {
        // only care about the worktable. then turn off spawning, hide the planes and hint, and tell everyone the bake can start
        if (!spawned.TryGetComponent(out Worktable worktable))
        {
            return;
        }

        spawned.transform.Rotate(0f, 180f, 0f, Space.Self);
        spawnTrigger.enabled = false;
        HidePlanes();
        placeHint.SetActive(false);

        // moving: the old table keeps the bake (bowl, step, pieces) so slide it over and delete the fresh copy
        // SetActive(false) first so its events unsubscribe straight away
        if (placed != null)
        {
            placed.transform.SetPositionAndRotation(spawned.transform.position, spawned.transform.rotation);
            spawned.SetActive(false);
            Destroy(spawned);
            Toast.Show("Worktable moved.");
            return;
        }

        placed = worktable;
        WorktablePlaced?.Invoke(worktable);
    }

    /// <summary>
    /// Move table button, shows the surfaces again so one more tap moves the table. false if theres no table yet
    /// </summary>
    public bool StartMove()
    {
        if (placed == null) return false;
        planeManager.enabled = true;
        foreach (ARPlane trackable in planeManager.trackables)
        {
            trackable.gameObject.SetActive(true);
        }
        spawnTrigger.enabled = true;
        return true;
    }

    private void HidePlanes()
    {
        // stop finding new planes and hide the ones we have so the table area looks clean
        planeManager.enabled = false;
        foreach (ARPlane trackable in planeManager.trackables)
        {
            trackable.gameObject.SetActive(false);
        }
    }
}