using UnityEngine;
using UnityEngine.Events;

public static class GameEvents
{
    public static UnityAction<int> OnTurnEnded;
    public static UnityAction<PieceController> OnPieceMovementComplete;
}
