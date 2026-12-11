using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// TASK 6: decides whether a released piece was dropped into the bowl.
/// On Worktable/Bowl (trigger Box Collider). Released + inside the trigger = dropped in the bowl.
/// </summary>
public class BowlDropZone : MonoBehaviour
{
    [Tooltip("Where accepted pieces fly to: Bowl/BowlPoint.")]
    [SerializeField] private Transform bowlPoint;

    // pieces inside the trigger right now (HashSet = no duplicates, fast Contains)
    private readonly HashSet<IngredientPiece> inside = new();

    private void OnEnable()
    {
        IngredientPiece.Released += OnPieceReleased;
    }

    private void OnDisable()
    {
        IngredientPiece.Released -= OnPieceReleased;
    }

    private void OnTriggerEnter(Collider other)
    {
        // find the piece that owns this collider (may be on a child), then remember it
        IngredientPiece piece = other.GetComponentInParent<IngredientPiece>();
        if (piece == null)
        {
            return;
        }
        inside.Add(piece);
        Debug.Log("in: " + piece.IngredientId);
    }

    private void OnTriggerExit(Collider other)
    {
        // same lookup, then forget it
        IngredientPiece piece = other.GetComponentInParent<IngredientPiece>();
        if (piece == null)
        {
            return;
        }
        inside.Remove(piece);
        Debug.Log("out: " + piece.IngredientId);
    }

    private void OnPieceReleased(IngredientPiece piece)
    {
        // ignore pieces dropped outside this bowl, or when no recipe is running
        if (!inside.Contains(piece))
        {
            return;
        }
        if (RecipeController.Instance == null)
        {
            return;
        }

        // the recipe decides; remove from the set either way (the piece leaves without a reliable OnTriggerExit)
        bool accepted = RecipeController.Instance.TryAdd(piece.IngredientId);
        if (accepted)
        {
            inside.Remove(piece);
            piece.PlayIntoBowl(bowlPoint);
        }
        else
        {
            inside.Remove(piece);
            piece.ReturnHome();
            Toast.Show("Not this step!");
            AudioManager.Play("nope");
        }
    }
}
