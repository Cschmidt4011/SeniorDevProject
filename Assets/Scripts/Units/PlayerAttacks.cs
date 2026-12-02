using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Targeting rules for player units. Attacks travel in a straight line (4 directions) up to AttackRange.
/// Walls and the board edge stop the shot, and the first unit in the line blocks anything behind it.
/// Replaced the previousWith AttackRange 1 this is a normal melee attack, so Brawler and Shooter share the same rule.
/// </summary>
public static class PlayerAttacks
{
    private static readonly Vector2Int[] Dirs =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    /// <summary>
    /// Every enemy tile this unit can hit from where it stands.
    /// </summary>
    public static HashSet<Vector2Int> GetTargets(Unit self, GridData grid, UnitDictionary units)
    {
        var targets = new HashSet<Vector2Int>();
        foreach (Vector2Int dir in Dirs)
        {
            for (int i = 1; i <= self.AttackRange; i++)
            {
                Vector2Int cell = self.Position + dir * i;
                if (!grid.InBounds(cell) || !grid.IsWalkableTerrain(cell)) break; // wall or edge stops the shot

                int id = grid.Get(cell).occupantID;
                if (id == 0) continue; // empty tile, keep travelling

                if (units.TryGetUnit(id, out Unit hit) && hit.IsEnemy && !hit.IsDead)
                    targets.Add(cell);
                break; // the first unit blocks the rest of the line
            }
        }
        return targets;
    }
}
