using System.Data.Common;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor.UI;
using UnityEngine;

public class Thwarter : IEnemyBehavior
{
    public void TakeTurn(Unit self, GridData grid, FloodFill floodFill,  UnitDictionary units)
    {
        Unit target = FindEnemey(self, units);
        if(target == null) return;

        var reachable = floodFill.GetReachable(self.Position, self.MoveRange);
        Vector2Int best = self.Position;
        int bestDist = Distance(self.Position, target.Position);

        foreach(var keyValuePair in reachable)
        {
            int d = Distance(keyValuePair.Key, target.Position);
            if(d < bestDist)
            {
                bestDist = d;
                best = keyValuePair.Key;
            }
        }

        if(best != self.Position) units.MoveUnit(self.Id, best);

        if (Distance(self.Position, target.Position) == 1)
        {
            units.AttackUnit(self.Id, target.Id);
            if(target.IsDead)
            {
                /// Currently removes unit from the UnitList, Debating whether or not to ammend this due to the Snapshot system.
                units.RemoveUnit(target.Id);
            }
        }


    }

    public Unit FindEnemey(Unit self, UnitDictionary units)
    {
        Unit nearest = null;
        int nearestdist = int.MaxValue;
        foreach(Unit u in units.GetAll)
        {
            if(u.IsEnemy) continue;
            int dist = Distance(self.Position, u.Position);
            if(nearestdist > dist)
            {
                nearestdist = dist;
                nearest = u;
            }
        }

        return nearest;
        
    }

    int Distance(Vector2Int a, Vector2Int b) =>
        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
}
