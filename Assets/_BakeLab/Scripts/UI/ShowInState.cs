using UnityEngine;

/// <summary>
/// shows a panel only in one game state (eg ResultsPanel in Results)
/// sits on the always on GameHUD root not the panel itself, cos a script on a hidden object never runs OnEnable so it would never subscribe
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