using System.Collections.Generic;
using UnityEngine;


public class Constrainer : IEnemyBehavior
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
        // Kings first; only goes after players once no structure is left.
        Unit target = EnemyHelpers.FindNearestStructure(self, units)
                   ?? EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return null;

        var tiles = new List<Vector2Int>();
        if (EnemyHelpers.Distance(self.Position, target.Position) <= self.AttackRange)
        {
            if (target.IsStructure) tiles.Add(target.Position);
            foreach (Vector2Int offset in Offsets)
            {
                Vector2Int cell = target.Position + offset;
                if (grid.InBounds(cell)) tiles.Add(cell);
            }
        }

        return EnemyPlan.Containing(self.Id, target.Id, tiles, Vector2Int.zero, self.Damage);
    }

    public static List<Vector2Int> TilesOnSelf(Vector2Int center, GridData grid)
    {
        var tiles = new List<Vector2Int>();
        foreach (Vector2Int offset in Offsets)
            if (grid.InBounds(center + offset)) tiles.Add(center + offset);

        tiles.Add(center);
        return tiles;
    }

    ///This needs to be changed to make it so that the artillerist tries to stay as far away from the player as possible,
    ///while remaining within attack range.
    public void Resolve(EnemyPlan plan, Unit self, GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        // Attack turn: hit whichever player units are standing on the locked tiles. No movement.
        if (plan.TargetTiles.Count > 0)
        {
            foreach (Vector2Int cell in plan.TargetTiles)
            {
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
            target = EnemyHelpers.FindNearestStructure(self, units)
                  ?? EnemyHelpers.FindNearestPlayer(self, units);
        if (target == null) return;

        EnemyHelpers.MoveToward(self, target.Position, grid, floodFill, units);
    }


}
