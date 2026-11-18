using System.Collections.Generic;
using UnityEngine;

public class FloodFill
{

    private readonly GridData grid;

    public FloodFill(GridData grid)
    {
        this.grid = grid;
    }
    
    public Dictionary<Vector2Int, int> GetReachable(Vector2Int start, int moveRange)
    {
        var dist = new Dictionary<Vector2Int, int> { [start] = 0 };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            if (dist[cur] == moveRange) continue;   // don't expand past the limit

            foreach (var next in grid.Neighbors(cur))
            {
                if (dist.ContainsKey(next)) continue;   // already visited
                if (!CanWalk(next)) continue;           // terrain/occupant check
                dist[next] = dist[cur] + 1;
                queue.Enqueue(next);
            }
        }
        return dist;   // every tile you can reach, with its step count
    }

    private bool CanWalk(Vector2Int cell)
    {
        return !grid.IsBlocked(cell);
    }

}
