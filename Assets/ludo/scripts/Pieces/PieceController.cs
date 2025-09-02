
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceController : MonoBehaviour
{
    public int OwnerPlayerIndex { get; private set; }
    public bool IsHome { get; private set; } = false;

    private int currentTileIndex = -1;
    public int PathIndex = 0;
    public List<Transform> path; // Path tiles this piece moves along

    public void Initialize(int playerIndex, List<Transform> movementPath)
    {
        OwnerPlayerIndex = playerIndex;
        path = movementPath;
        currentTileIndex = -1; // off-board initially
        transform.position = path[0].position; // starting position
    }

    public void Move(int steps)
    {
        if (IsHome) return;

        StartCoroutine(MoveAlongPath(steps));
    }

    private IEnumerator MoveAlongPath(int steps)
    {
        int targetIndex = currentTileIndex + steps;

        if (targetIndex >= path.Count)
        {
            Debug.Log("Cannot move, would exceed home");
            yield break;
        }

        for (int i = 1; i <= steps; i++)
        {
            currentTileIndex++;
            Vector3 nextPos = path[currentTileIndex].position;
            yield return MoveToTile(nextPos);
        }

        if (currentTileIndex == path.Count - 1)
        {
            IsHome = true;
            Debug.Log($"Player {OwnerPlayerIndex} piece reached home!");
        }

        CaptureIfNeeded();

        GameEvents.OnPieceMovementComplete?.Invoke(this);
    }

    private IEnumerator MoveToTile(Vector3 targetPos)
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 start = transform.position;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(start, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
    }

    private void CaptureIfNeeded()
    {
        foreach (var piece in FindObjectsOfType<PieceController>())
        {
            if (piece == this) continue;
            if (piece.OwnerPlayerIndex == OwnerPlayerIndex) continue;

            if (Vector3.Distance(piece.transform.position, transform.position) < 0.1f)
            {
                Debug.Log($"Player {OwnerPlayerIndex} captured Player {piece.OwnerPlayerIndex}'s piece!");
                piece.SendToStart();
            }
        }
    }

    public void SendToStart()
    {
        currentTileIndex = -1;
        IsHome = false;
        transform.position = path[0].position;
    }
}

