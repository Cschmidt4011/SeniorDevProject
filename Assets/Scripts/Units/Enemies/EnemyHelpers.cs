using UnityEngine;

/// <summary>
/// Every enemy type will use this helper class to some extent. Provides the movement code.
/// Eventually will provide specialized movement functions for other enemy types...
/// Stateless: everything it needs is passed in.
/// </summary>
public static class EnemyHelpers
{
    /// <summary>
    /// Manhattan distance.
    /// </summary>
    public static int Distance(Vector2Int a, Vector2Int b) =>
        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    /// <summary>
    /// Returns the closest living player unit to self, or null if there are none.
    /// </summary>
    public static Unit FindNearestPlayer(Unit self, UnitDictionary units)
    {
        Unit nearest = null;
        int nearestDist = int.MaxValue;
        foreach (Unit u in units.GetAll)
        {
            if (u.IsEnemy || u.IsDead) continue;
            int dist = Distance(self.Position, u.Position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = u;
            }
        }
        return nearest;
    }

    /// <summary>
    /// Returns the closest living structure to self, or null if there are none.
    /// </summary>
    public static Unit FindNearestStructure(Unit self, UnitDictionary units)
    {
        Unit nearest = null;
        int nearestDist = int.MaxValue;
        foreach (Unit u in units.GetAll)
        {
            if (!u.IsStructure || u.IsDead) continue;
            int dist = Distance(self.Position, u.Position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = u;
            }
        }
        return nearest;
    }

    /// <summary>
    /// Moves self to the reachable tile closest to targetCell. Stays put if no tile is closer than where it already is.
    /// Returns true if the unit moved.
    /// </summary>
    public static bool MoveToward(Unit self, Vector2Int targetCell, GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        //
        var reachable = floodFill.GetReachable(self.Position, self.MoveRange);
        var steps = floodFill.GetReachable(targetCell, int.MaxValue, self.Position);

        if (!steps.TryGetValue(self.Position, out int bestDist)) return false;
        Vector2Int best = self.Position;

        foreach (Vector2Int cell in reachable.Keys)
        {
            // FloodFill already skips walls and occupied tiles, so this only skips our own tile.
            if (!grid.CanEnter(cell)) continue;
            if (!steps.TryGetValue(cell, out int d)) continue;

            if (d < bestDist)
            {
                bestDist = d;
                best = cell;
            }
        }

        if (best == self.Position) return false;
        return units.MoveUnit(self.Id, best);
    }
}
