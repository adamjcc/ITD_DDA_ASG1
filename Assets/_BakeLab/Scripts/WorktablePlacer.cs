using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;   // ObjectSpawner
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets; // ARInteractorSpawnTrigger

public class WorktablePlacer : MonoBehaviour
{
    public static event Action<Worktable> WorktablePlaced;

    [SerializeField] private ObjectSpawner spawner;
    [SerializeField] private ARInteractorSpawnTrigger spawnTrigger;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject placeHint;

    private void OnEnable()
    {
        /* subscribe OnObjectSpawned to spawner.objectSpawned (C# event: +=) */
        spawner.objectSpawned += OnObjectSpawned;
    }
    private void OnDisable()
    {
        /* unsubscribe it (-=) */
        spawner.objectSpawned -= OnObjectSpawned;
    }

    private void OnObjectSpawned(GameObject spawned)
    {
        // 1. if 'spawned' has no Worktable component (TryGetComponent), return
        // 2. switch the spawn trigger off so later taps spawn nothing
        // 3. HidePlanes()
        // 4. hide the place hint
        // 5. raise WorktablePlaced with the Worktable (remember ?.Invoke)
        if (!spawned.TryGetComponent(out Worktable worktable))
        {
            return;
        }

        spawned.transform.Rotate(0f, 180f, 0f, Space.Self);
        spawnTrigger.enabled = false;
        HidePlanes();
        placeHint.SetActive(false);
        WorktablePlaced?.Invoke(worktable);
    }

    private void HidePlanes()
    {
        // stop finding new planes (planeManager.enabled = false),
        // then loop over planeManager.trackables and switch each plane's gameObject off
        planeManager.enabled = false;
        foreach (ARPlane trackable in planeManager.trackables)
        {
            trackable.gameObject.SetActive(false);
        }
    }
}