using System.Collections.Generic;
using UnityEngine;
using System.Collections;

/// <summary>
/// EnemyAi exists as a controller of the enemyAI. What UnitDictionary is to Unit, EnemyAI is to any class related to Enemy AI.
/// </summary>
public class EnemyAI
{
    private readonly GridData Grid;
    private readonly FloodFill FloodFill;
    private readonly UnitDictionary Units;
    private List<EnemyPlan> plans = new List<EnemyPlan>();
    public IReadOnlyList<EnemyPlan> Plans => plans;

    public EnemyAI(GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        Grid = grid;
        FloodFill = floodFill;
        Units = units;
    }

    /// <summary>
    /// EnactEnemyTurn is now an IEnumerator so it can be called as a Couroutine, to delay the enemies actions (So they dont all happen at once).
    /// Where as it calls each enemy plan it now delays itself whatever amount of seconds is called in the function.
    /// </summary>
    /// <param name="delay"></param>
    /// <param name="onStep"></param>
    /// <returns></returns>
    public IEnumerator EnactEnemyTurn(float delay, System.Action onStep)
    {
        foreach(EnemyPlan plan in plans)
        {
            if(!Units.TryGetUnit(plan.AttackerID, out Unit attacker) || attacker.IsDead) continue;
            GetBehavior(attacker.Type).Resolve(plan, attacker, Grid, FloodFill, Units);
            onStep?.Invoke(); //onStep isnt null, call it. This will call the UpdateVisuals() function so that after each plan, is completed in the loop itll update visuals.
            yield return new WaitForSeconds(delay);
        }

        PlanEnemyTurn();
    }
    

    /// <summary>
    /// Every living enemy decides what it will do next enemy turn. The plans are shown to the player during their turn.
    /// Called at the end of each enemy turn, and once at the start of the game so turn 1 has plans too.
    /// </summary>
    public void PlanEnemyTurn()
    {
        plans.Clear();
        var enemies = new List<Unit>();
        foreach(Unit u in Units.GetAll)
        {
            if(u.IsEnemy && !u.IsDead) enemies.Add(u);
        }

        foreach(var enemy in enemies)
        {
            Debug.Log("Planning");
            EnemyPlan plan = GetBehavior(enemy.Type).PlanTurn(enemy, Grid, FloodFill, Units);
            Debug.Log(enemy.Position);
            if (plan != null) plans.Add(plan);
        }
    }

        public void OnUnitPushed(Unit unit, GridData grid)
    {
        foreach (EnemyPlan plan in plans)
        {
            if (plan.AttackerID == unit.Id && plan.mode == GamePlan.Containing && plan.TargetTiles.Count > 0)
                plan.SetTargetTiles(Constrainer.TilesOnSelf(unit.Position, grid));
        }
    }

    private List<EnemyPlan> savedPlans = new List<EnemyPlan>();

    public void SavePlans() => savedPlans = plans.ConvertAll(p => p.Clone());
    public void RestorePlans() => plans = savedPlans.ConvertAll(p => p.Clone());

    IEnemyBehavior GetBehavior(EnemyType type)
    {
        switch (type)
        {
            default: return new Thwarter();

            case EnemyType.Constrainer: return new Constrainer();
            case EnemyType.Broker: return new Broker();
        }

    }
}