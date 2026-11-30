using UnityEngine;

public class ObjectiveController
{

    private readonly int TurnGoal;

    public enum GameState
    {
        Ongoing, Won, Lost
    }

    public GameState currenState { get; private set; } = GameState.Ongoing;

    public ObjectiveController(int turngoal)
    {
        TurnGoal = turngoal;
    }


    public GameState SurviveCheck(TurnController turn, UnitDictionary units)
    {
        bool playerAlive = false;
        bool structureAlive = false;

        foreach(Unit u in units.GetAll)
        {
            if(u.IsEnemy || u.IsDead) continue;
            if (u.IsStructure) structureAlive = true;
            else playerAlive = true;
        }

        if (!playerAlive || !structureAlive) currenState = GameState.Lost; 
        else if(turn.TurnNumber > TurnGoal) currenState = GameState.Won;
        else currenState = GameState.Ongoing;

        return currenState;
    }
}
