using UnityEngine;

/// <summary>
/// TASK 8: reusable "show this panel only in state X".
///
/// WHERE: already added for you on the GameHUD root, with showIn = Results and
///        panel = ResultsPanel. Add more copies for any other panel that belongs to one state.
///
/// WHY IT SITS ON THE ALWAYS-ON ROOT (not on the panel itself): a script on a hidden
/// object never runs OnEnable, so it would never subscribe and never hear "show yourself".
/// Same lesson as Toast and StepAction.
///
/// FUNCTIONS
///   OnEnable  : subscribe to GameManager.StateChanged, then sync once with the CURRENT
///               state (GameManager.Instance.State) in case the state changed before we subscribed.
///   OnDisable : unsubscribe.
///   OnStateChanged : panel.SetActive(s == showIn); that single bool line is the whole job.
/// </summary>
public class ShowInState : MonoBehaviour
{
    [SerializeField] private GameState showIn = GameState.Results;
    [SerializeField] private GameObject panel;

    private void OnEnable()
    {
        GameManager.StateChanged += OnStateChanged;
        if (GameManager.Instance != null)
        {
            OnStateChanged(GameManager.Instance.State);
        }
    }

    private void OnDisable()
    {
        GameManager.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState s)
    {
        if (panel != null)
        {
            panel.SetActive(s == showIn);
        }
    }
}