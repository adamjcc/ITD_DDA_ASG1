using UnityEngine;

public class Worktable : MonoBehaviour
{
    public static Worktable Current { get; private set; }

    [SerializeField] private Transform bowlPoint;
    [SerializeField] private Transform arrowPivot;

    public Transform BowlPoint => bowlPoint;
    public Transform ArrowPivot => arrowPivot;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        // if Current is still this one, set it back to null (statics outlive the scene!)
        if (Current == this)
        {
            Current = null;
        }
    }
}
