using UnityEngine;

public class NetworkPlayer : PlayerController
{
  
    public override void OnTurnStart()
    {
        if (!IsLocalPlayer()) return;
        Debug.Log($"Network Player {PlayerIndex}'s Turn (local)");
        
        // Show dice UI only for local user
        // UIManager.Instance.ShowDiceButton(() => {
        //     int rolled = Dice.Roll();
        //     SendDiceRollToNetwork(rolled);
        //     OnDiceRolled(rolled);
        // });
    }

    public override void OnDiceRolled(int value)
    {
        // Show movable pieces
        // UIManager.Instance.ShowMovablePieces(PlayerIndex, value, (piece) => {
        //     piece.Move(value);
        //     SendMoveToNetwork(piece, value);
        //     OnPieceMoved();
        // });
    }

    public override void OnPieceMoved()
    {
        EndTurn();
    }

    private bool IsLocalPlayer()
    {
        // Implement Photon or Netcode check here
        return true; // Placeholder
    }

    private void SendDiceRollToNetwork(int value)
    {
        // Send value to server
    }

    private void SendMoveToNetwork(PieceController piece, int value)
    {
        // Sync move across clients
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