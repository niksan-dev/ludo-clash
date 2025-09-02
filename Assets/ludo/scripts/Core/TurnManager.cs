using System;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;
    private int currentTurn;
    private List<PlayerController> players;

    private void Awake()
    {
        Instance  = this;
    }

    public void StartGame(List<PlayerController> playerList)
    {
        players = playerList;
        currentTurn = 0;
        StartTurn();
    }

    private void StartTurn()
    {
        Debug.Log($"Player {currentTurn}'s Turn");
        players[currentTurn].OnTurnStart();
    }

    public void EndTurn()
    {
        currentTurn = (currentTurn + 1) % players.Count;
        StartTurn();
    }

    private void OnEnable()
    {
        GameEvents.OnTurnEnded += HandleTurnEnd;
    }

    private void OnDisable()
    {
        GameEvents.OnTurnEnded -= HandleTurnEnd;
    }

    private void HandleTurnEnd(int playerIndex)
    {
        EndTurn();
    }
    
    public PlayerController GetCurrentPlayer()
    {
        return players[currentTurn];
    }
}
