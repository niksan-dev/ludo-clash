using System.Collections.Generic;
using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    public static PieceSpawner Instance;

    [Header("Piece Prefab")]
    public GameObject piecePrefab;

    [Header("Spawn Positions")]
    public List<Transform> redSpawns;
    public List<Transform> blueSpawns;
    public List<Transform> greenSpawns;
    public List<Transform> yellowSpawns;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public List<PieceController> SpawnPiecesForPlayer(int playerIndex)
    {
        List<Transform> spawnPoints = GetSpawnPoints(playerIndex);
       // List<Transform> path = BoardManager.Instance.GetPathForPlayer(playerIndex);//TODO:@santosh

        List<PieceController> pieces = new List<PieceController>();

        foreach (var spawn in spawnPoints)
        {
            GameObject pieceGO = Instantiate(piecePrefab, spawn.position, Quaternion.identity);
            PieceController piece = pieceGO.GetComponent<PieceController>();
           // piece.Initialize(playerIndex, path);//TODO:@santosh
            pieces.Add(piece);
        }

        return pieces;
    }

    private List<Transform> GetSpawnPoints(int playerIndex)
    {
        switch (playerIndex)
        {
            case 0: return redSpawns;
            case 1: return blueSpawns;
            case 2: return greenSpawns;
            case 3: return yellowSpawns;
            default: return null;
        }
    }
}