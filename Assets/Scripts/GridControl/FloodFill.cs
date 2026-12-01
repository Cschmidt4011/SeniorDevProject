using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Populates the grid and pulls the tiles near whatever calls it. 
/// The basis of our movement and gives us the 2D grid for navigation rather than utilizing 3D space.
/// </summary>
public class FloodFill
{

    private readonly GridData grid;

    public FloodFill(GridData grid)
    {
        this.grid = grid;
    }
    
    /// <summary>
    /// Returns a Dictionary<Vector2Int, int> with every traversable (Walkable) tile. 
    /// Due to the nature of the CanWalk Function, it will exempt any type of blockage (I.e Not Empty).  
    /// </summary>
    /// <param name="start"></param>
    /// <param name="moveRange"></param>
    /// <returns></returns>
    public Dictionary<Vector2Int, int> GetReachable(Vector2Int start, int moveRange, Vector2Int? ignore = null)
    {
        var dist = new Dictionary<Vector2Int, int> { [start] = 0 };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            //If we exceed the moverange nothing will be queued.
            if (dist[cur] >= moveRange) continue;

            foreach (var next in grid.Neighbors(cur))
            {
                if (dist.ContainsKey(next)) continue;   // already visited
                if (next != ignore && !CanWalk(next)) continue; // now will ignore specified tiles. terrain/occupant check
                dist[next] = dist[cur] + 1;
                queue.Enqueue(next);
            }
        }
        return dist;   // every tile you can reach, with its step count
    }


    private bool CanWalk(Vector2Int cell)
    {
        
        return grid.CanEnter(cell);
    }

}
