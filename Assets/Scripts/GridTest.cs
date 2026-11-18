using UnityEngine;

public class GridTest : MonoBehaviour
{
    void Start()
    {
        var grid = new GridData(8, 8);

        Test(grid, new Vector2Int(0, 0));   // corner: expect 2
        Test(grid, new Vector2Int(3, 0));   // edge: expect 3
        Test(grid, new Vector2Int(3, 3));   // middle: expect 4

        var fill = new FloodFill(grid);
        grid.Set(new Vector2Int(4,3), new Tile { terrain = Terrain.Blocked});
        var reachable = fill.GetReachable(new Vector2Int(3, 3), 3);
        Debug.Log("Reachable tiles: " + reachable.Count);
    }

    void Test(GridData grid, Vector2Int cell)
    {
        int count = 0;
        foreach (var n in grid.Neighbors(cell))
            count++;
        Debug.Log($"{cell} has {count} neighbors");
    }
}