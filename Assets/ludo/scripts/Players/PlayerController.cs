using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerController : MonoBehaviour
{
    protected List<PieceController> pieces;
    public int PlayerIndex { get; protected set; }
    public Color PlayerColor { get; protected set; }

    public virtual void Initialize(int index, Color color)
    {
        PlayerIndex = index;
        PlayerColor = color;
    }
    public void AssignPieces(List<PieceController> spawnedPieces)
    {
        pieces = spawnedPieces;
    }

    public List<PieceController> GetPieces()
    {
        return pieces;
    }

    public virtual void OnTurnStart()
    {
        Debug.Log($"Player {PlayerIndex} turn started.");
        // UI enable dice for local, auto roll for AI
    }
    public virtual void OnDiceRolled(int value) { }
    public virtual void OnPieceMoved() { }

    protected void EndTurn()
    {
        GameEvents.OnTurnEnded?.Invoke(PlayerIndex);
    }
}


