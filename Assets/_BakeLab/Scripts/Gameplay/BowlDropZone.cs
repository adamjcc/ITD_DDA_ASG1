using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// on the bowls trigger collider, a piece thats released while inside the trigger counts as dropped in the bowl
/// </summary>
public class BowlDropZone : MonoBehaviour
{
    [Tooltip("Where accepted pieces fly to: Bowl/BowlPoint.")]
    [SerializeField] private Transform bowlPoint;

    // pieces inside the trigger right now (HashSet so no duplicates + fast Contains)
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
        // the collider might be on a child so find the piece that owns it
        IngredientPiece piece = other.GetComponentInParent<IngredientPiece>();
        if (piece == null)
        {
            return;
        }
        inside.Add(piece);
    }

    private void OnTriggerExit(Collider other)
    {
        // same lookup then forget it
        IngredientPiece piece = other.GetComponentInParent<IngredientPiece>();
        if (piece == null)
        {
            return;
        }
        inside.Remove(piece);
    }

    private void OnPieceReleased(IngredientPiece piece)
    {
        // ignore pieces dropped outside this bowl or when no recipe is running
        if (!inside.Contains(piece))
        {
            return;
        }
        if (RecipeController.Instance == null)
        {
            return;
        }

        // the recipe decides, remove it from the set either way (it leaves without a reliable OnTriggerExit)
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
