using UnityEngine;

public class LocalPlayer : PlayerController
{
    public override void OnTurnStart()
    {
        Debug.Log($"Local Player {PlayerIndex}'s Turn");
        // Show dice roll UI, wait for player input
       
    }

    public override void OnDiceRolled(int value)
    {
        Debug.Log($"Local Player {PlayerIndex} rolled {value}");
        // Show movable pieces
        // UIManager.Instance.ShowMovablePieces(PlayerIndex, value, (piece) => {
        //     piece.Move(value);
        //     OnPieceMoved();
        // });
    }

    public override void OnPieceMoved()
    {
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
