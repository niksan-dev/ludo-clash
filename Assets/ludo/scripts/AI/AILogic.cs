using System.Collections.Generic;
using UnityEngine;

public static class AILogic
{
    /// <summary>
    /// Selects the best movable piece for the given player and dice roll.
    /// </summary>
    public static PieceController SelectPiece(int playerIndex, int diceValue)
    {
        List<PieceController> movablePieces = GetMovablePieces(playerIndex, diceValue);

        if (movablePieces.Count == 0)
            return null;

        // Priority 1: Can capture opponent
        foreach (var piece in movablePieces)
        {
            if (WillCaptureOpponent(piece, diceValue))
                return piece;
        }

        // Priority 2: Piece in base, allow it to enter
        foreach (var piece in movablePieces)
        {
            if (IsInBase(piece) && diceValue == 6)
                return piece;
        }

        // Priority 3: Move furthest advanced piece
        PieceController bestAdvance = null;
        int maxIndex = -1;

        foreach (var piece in movablePieces)
        {
            if (piece.IsHome) continue;
            if (piece.PathIndex > maxIndex)
            {
                maxIndex = piece.PathIndex;
                bestAdvance = piece;
            }
        }

        if (bestAdvance != null)
            return bestAdvance;

        // Priority 4: Fallback to first available
        return movablePieces[0];
    }

    private static List<PieceController> GetMovablePieces(int playerIndex, int diceValue)
    {
        List<PieceController> allPieces = new List<PieceController>(
            GameObject.FindObjectsOfType<PieceController>());

        List<PieceController> result = new List<PieceController>();

        foreach (var piece in allPieces)
        {
            if (piece.OwnerPlayerIndex != playerIndex)
                continue;

            if (IsValidMove(piece, diceValue))
                result.Add(piece);
        }

        return result;
    }

    private static bool IsValidMove(PieceController piece, int diceValue)
    {
        if (piece.IsHome) return false;

        int newIndex = piece.PathIndex + diceValue;
        return newIndex < piece.path.Count;
    }

    private static bool IsInBase(PieceController piece)
    {
        return piece.PathIndex < 0;
    }

    private static bool WillCaptureOpponent(PieceController piece, int diceValue)
    {
        int targetIndex = piece.PathIndex + diceValue;
        if (targetIndex >= piece.path.Count) return false;

        Vector3 targetPos = piece.path[targetIndex].position;

        foreach (var other in GameObject.FindObjectsOfType<PieceController>())
        {
            if (other.OwnerPlayerIndex == piece.OwnerPlayerIndex)
                continue;

            if (other.IsHome) continue;

            if (Vector3.Distance(other.transform.position, targetPos) < 0.1f)
                return true;
        }

        return false;
    }
}
