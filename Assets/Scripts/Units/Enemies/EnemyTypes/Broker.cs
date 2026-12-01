using System.Collections.Generic;
using System.Threading;
using UnityEngine;


public class Broker : IEnemyBehavior
{
    private static readonly Vector2Int[] Offsets =
    {Vector2Int.left, Vector2Int.left * 2,
    Vector2Int.right, Vector2Int.right * 2};

    /// <summary>
    /// If the nearest player is within attack range, locks in the tiles around where that player is standing right now.
    /// The player can step out of them during their turn. 
    /// </summary>
    public EnemyPlan PlanTurn(Unit self, GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        Unit target = EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return null;

        var offsets = new List<Vector2Int>();
        Vector2Int delta = target.Position - self.Position;
        bool aligned = delta.x == 0 || delta.y == 0;

        if (aligned && EnemyHelpers.Distance(self.Position, target.Position) <= self.AttackRange)
        {
            var dir = new Vector2Int(System.Math.Sign(delta.x), System.Math.Sign(delta.y));
            for (int i = 1; i <= self.AttackRange; i++)
                offsets.Add(dir * i);
        }

        return EnemyPlan.Locked(self.Id, offsets, Vector2Int.zero, self.Damage);
    }

    ///This needs to be changed to make it so that the artillerist tries to stay as far away from the player as possible,
    ///while remaining within attack range.
    public void Resolve(EnemyPlan plan, Unit self, GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        // Attack turn: hit whichever player units are standing on the locked tiles. No movement.
        if (plan.Offsets.Count > 0)
        {
            foreach (Vector2Int offset in plan.Offsets)
            {
                Vector2Int cell = self.Position + offset;
                if(!grid.InBounds(cell)) continue;

                int id = grid.Get(cell).occupantID;
                if (id == 0 || !units.TryGetUnit(id, out Unit victim) || victim.IsDead) continue;

                units.AttackUnit(self.Id, id);
                if (victim.IsDead)
                {
                    /// Currently removes unit from the UnitList, Debating whether or not to ammend this due to the Snapshot system.
                    units.RemoveUnit(id);
                }
            }
            return;
        }

        // No tiles planned
        if (!units.TryGetUnit(plan.TargetID, out Unit target))
            target = EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return;

        EnemyHelpers.MoveToward(self, target.Position, grid, floodFill, units);
    }


}
