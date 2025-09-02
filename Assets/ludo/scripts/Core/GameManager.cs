
using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private BoardManager boardManager;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private List<PlayerController> players;
    [SerializeField] private List<Color> playerColors;
    public int TotalPlayers => players.Count;
    public GameMode CurrentMode { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void InitializeGame(GameMode mode, int boardSize, int playerCount)
    {
        CurrentMode = mode;
        boardManager.GenerateBoard(BoardType.FullBoard);
        CreatePlayers(mode, playerCount);
        turnManager.StartGame(players);
    }

    private void CreatePlayers(GameMode mode, int count)
    {
        players.Clear();

        for (int i = 0; i < count; i++)
        {
            PlayerController player;

            if (mode == GameMode.VsAI && i == 1)
                player = new GameObject("AIPlayer").AddComponent<AIPlayer>();
            else if (mode == GameMode.Online)
                player = new GameObject("NetworkPlayer").AddComponent<NetworkPlayer>();
            else
                player = new GameObject("LocalPlayer").AddComponent<LocalPlayer>();

            player.Initialize(i, playerColors[i]);
            players.Add(player);
        }
    }
}


public enum GameMode
{
    Local,
    VsAI,
    Online
}
