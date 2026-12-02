using UnityEngine;

public class ObjectiveController
{

    private readonly int TurnGoal;

    /// <summary>
    /// Could set a Serializible Field on the Grid Contoller (Or whatever Event System) and set that Objective State to that specifically based on what level we are doing.
    /// </summary>
    public enum ObjectiveType
    {
        protect, survival, clear   
    }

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
