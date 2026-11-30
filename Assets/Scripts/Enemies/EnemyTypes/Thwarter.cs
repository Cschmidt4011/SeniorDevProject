using UnityEngine;

/// <summary>
/// Picks the nearest player unit, chases it, and attacks once it is in range.
/// </summary>
public class Thwarter : IEnemyBehavior
{
    public EnemyPlan PlanTurn(Unit self, GridData grid, FloodFill floodfill, UnitDictionary units)
    {
        Unit target = EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return null;
        return EnemyPlan.Tracking(self.Id, target.Id, self.Damage);
    }

    public void Resolve(EnemyPlan plan, Unit self, GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        if (!units.TryGetUnit(plan.TargetID, out Unit target))
            target = EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return;

        EnemyHelpers.MoveToward(self, target.Position, grid, floodFill, units);

        // Uses AttackRange so it matches the threat preview in GridController (same as "== 1" while the range is 1).
        if (EnemyHelpers.Distance(self.Position, target.Position) <= self.AttackRange)
        {
            units.AttackUnit(self.Id, target.Id);
            if (target.IsDead)
            {
                /// Currently removes unit from the UnitList, Debating whether or not to ammend this due to the Snapshot system.
                units.RemoveUnit(target.Id);
            }
        }
    }
}
