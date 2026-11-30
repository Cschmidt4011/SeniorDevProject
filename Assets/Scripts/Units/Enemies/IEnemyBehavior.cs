using UnityEngine;

/// <summary>
/// This is needed so that we can assume that each enemy has their own way to taketurn 
/// rather than verifying each parameter a unit type has when called.
/// </summary>
public interface IEnemyBehavior
{
    EnemyPlan PlanTurn(Unit self, GridData grid, FloodFill floodFill, UnitDictionary units);
    void Resolve(EnemyPlan plan, Unit self, GridData grid, FloodFill floodFill, UnitDictionary units);
    
}