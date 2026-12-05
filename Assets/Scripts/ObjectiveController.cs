using UnityEngine;

public class ObjectiveController
{

    private readonly int TurnGoal;
    public int Goal => TurnGoal; // read-only access for the UI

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

    public ObjectiveType Type { get; }

    // Player-facing text for the current objective, for the in-level UI.
    public string Description => Type switch
    {
        ObjectiveType.protect  => (KingCount > 1 ? "Protect every King" : "Protect the King") + " and survive " + TurnGoal + " turns",
        ObjectiveType.survival => "Survive " +  TurnGoal + " turns",
        ObjectiveType.clear    => "Defeat all enemies",
        _ => ""
    };

    // How many Kings the level starts with. Dead Kings are removed from the unit list,
    // so losing one shows up as fewer living Kings than this.
    public int KingCount { get; }

    public ObjectiveController(int turngoal, int kingCount, ObjectiveType type = ObjectiveType.protect)
    {
        TurnGoal = turngoal;
        KingCount = kingCount;
        Type = type;
    }


    public GameState SurviveCheck(TurnController turn, UnitDictionary units)
    {
        bool playerAlive = false;
        bool enemyAlive = false;
        int kingsAlive = 0;

        foreach(Unit u in units.GetAll)
        {
            if (u.IsDead) continue;
            if (u.IsEnemy) enemyAlive = true;
            else if (u.IsStructure) kingsAlive++;
            else playerAlive = true;
        }

        // Every King has to survive: losing any one of them is a loss.
        if (!playerAlive || kingsAlive < KingCount) currenState = GameState.Lost;
        // Early win: wiping out every enemy ends the level before the turn goal.
        else if (!enemyAlive) currenState = GameState.Won;
        else if(turn.TurnNumber > TurnGoal) currenState = GameState.Won;
        else currenState = GameState.Ongoing;

        return currenState;
    }
}
