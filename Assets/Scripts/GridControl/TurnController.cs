using UnityEngine;

public enum Phase
{
    PlayerTurn, EnemyTurn
}

public class TurnController
{
    private readonly UnitDictionary unit;

    public Phase currentPhase = Phase.PlayerTurn;
    public int TurnNumber = 1;

    public bool IsPlayerTurn => currentPhase == Phase.PlayerTurn;

    public void EndPlayerTurn()
    {
        currentPhase = Phase.EnemyTurn;
    }

    public void EndEnemyTurn()
    {
        currentPhase = Phase.PlayerTurn;
        TurnNumber++;
    }
}
