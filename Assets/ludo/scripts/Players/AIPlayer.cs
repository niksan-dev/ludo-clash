using System.Collections;
using UnityEngine;
public class AIPlayer : PlayerController
{
    
    public override void OnTurnStart()
    {
        Debug.Log($"Local Player {PlayerIndex}'s Turn");
        // Show dice roll UI, wait for player input
        StartCoroutine(AITurnRoutine());
    }

    private IEnumerator AITurnRoutine()
    {
        yield return new WaitForSeconds(1f); // Wait before rolling
        int rolled = Dice.Roll();
        Debug.Log($"AI {PlayerIndex} rolled {rolled}");

        yield return new WaitForSeconds(1f); // Simulate thinking

        PieceController chosenPiece = AILogic.SelectPiece(PlayerIndex, rolled);
        if (chosenPiece != null)
        {
            chosenPiece.Move(rolled);
        }

        yield return new WaitForSeconds(1f);
        EndTurn();
    }
    
    private void OnEnable()
    {
        GameEvents.OnPieceMovementComplete += HandlePieceMoved;
    }

    private void OnDisable()
    {
        GameEvents.OnPieceMovementComplete -= HandlePieceMoved;
    }

    private void HandlePieceMoved(PieceController piece)
    {
        if (piece.OwnerPlayerIndex == PlayerIndex)
        {
            OnPieceMoved(); // from base Player class
        }
    }
}
