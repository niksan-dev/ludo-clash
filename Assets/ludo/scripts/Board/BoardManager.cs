using System.Collections.Generic;
using UnityEngine;

public enum BoardType
{
    FullBoard,   // 52 steps + home path (classic Ludo)
    MiniBoard,   // Smaller version (24–32 steps)
    QuickBoard   // Very short (12–16 steps) fast matches
}

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; private set; }

    [Header("Board Settings")]
    public BoardType boardType = BoardType.FullBoard;
    public Transform boardRoot; // parent where tiles will be spawned
    public GameObject tilePrefab;

    private Dictionary<int, List<Tile>> playerPaths = new(); // per player path

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }



    private void Start()
    {
        GenerateBoard(boardType);
    }

    public void GenerateBoard(BoardType type)
    {
        ClearBoard();

        int mainPathLength = GetMainPathLength(type);
        int homePathLength = GetHomePathLength(type);

        for (int player = 0; player < 4; player++)
        {
            List<Tile> path = new List<Tile>();

            // Main path
            for (int i = 0; i < mainPathLength; i++)
            {
                Tile tile = SpawnTile(i, TileType.Normal, boardRoot);
                path.Add(tile);
            }

            // Home entrance tile
            Tile entrance = SpawnTile(-1, TileType.HomeEntrance, boardRoot);
            entrance.Initialize(-1, TileType.HomeEntrance, player);
            path.Add(entrance);

            // Home path
            for (int i = 0; i < homePathLength; i++)
            {
                Tile tile = SpawnTile(i, TileType.Home, boardRoot);
                tile.Initialize(i, TileType.Home, player);
                path.Add(tile);
            }

            playerPaths[player] = path;
        }

        Debug.Log($"Board Generated: {type}, Path length {mainPathLength}");
    }

    private Tile SpawnTile(int index, TileType type, Transform parent)
    {
        GameObject go = Instantiate(tilePrefab, parent);
        Tile tile = go.GetComponent<Tile>();
        tile.Initialize(index, type);
        return tile;
    }

    private int GetMainPathLength(BoardType type)
    {
        return type switch
        {
            BoardType.FullBoard => 52,
            BoardType.MiniBoard => 32,
            BoardType.QuickBoard => 16,
            _ => 52
        };
    }

    private int GetHomePathLength(BoardType type)
    {
        return type switch
        {
            BoardType.FullBoard => 6,
            BoardType.MiniBoard => 4,
            BoardType.QuickBoard => 2,
            _ => 6
        };
    }

    private void ClearBoard()
    {
        for (int i = boardRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(boardRoot.GetChild(i).gameObject);
        }
        playerPaths.Clear();
    }

    public List<Tile> GetPathForPlayer(int playerIndex)
    {
        return playerPaths.ContainsKey(playerIndex) ? playerPaths[playerIndex] : null;
    }
}
