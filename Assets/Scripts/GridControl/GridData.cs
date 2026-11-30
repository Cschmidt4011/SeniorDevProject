using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

//Terrain varies based on the level, required for looking up and referencing what is in the position.
public enum Terrain { Empty, Wall, Blocked }

/// <summary>
/// The basis of any 2D tile, Our information about the object sitting on the space is here rather than attached to individual game objects...
/// </summary>
public struct Tile
{
    public Terrain terrain;
    //a 0 occupantID represents an empty tile, from 1 and up it will be unique IDS that store a specific Enemy or Ally unit.
    public int occupantID;
}

public class GridData
{
    public readonly int width, height;
    private Tile[,] tiles; 
    public GridData(int w, int h)
    {
        width = w;
        height = h;
        tiles = new Tile[width, height];
    }

    private static readonly Vector2Int[] Dirs =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };


    /// <summary>
    /// Utilizes an IEnumerable to avoid any errors or Exceptions from missing values. In the GridController it is necessary that this is an IEnumerable so we can utilize .TryGetValue
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Vector2Int> Neighbors(Vector2Int c)
    {
        foreach (var d in Dirs)
            if (InBounds(c + d)) yield return c + d;
    }

    //Needed for the FloodFill Class when determininig what is reachable.
    public bool IsBlocked(Vector2Int c) => tiles[c.x, c.y].terrain == Terrain.Blocked;

    public bool InBounds(Vector2Int c) =>
    c.x >= 0 && c.x < width && c.y >= 0 && c.y < height;


    //Utilizing Cases so if additional terrain types are introduce it is easier to add (Doubt)
    public bool IsWalkableTerrain(Vector2Int c)
    {
        //Walls and Blocked Paths are generally unwalkable for now... May merge Walls and Blocked into the same thing.
        switch(tiles[c.x, c.y].terrain)
        {
            case Terrain.Wall:
            case Terrain.Blocked:
                return false;
            default:
                return true;
        }
    }
    public bool IsOccupied(Vector2Int c) => tiles[c.x, c.y].occupantID != 0;

    //Combines the three functions above us, very important for the GridController.
    public bool CanEnter(Vector2Int c) =>
    InBounds(c) && IsWalkableTerrain(c) && !IsOccupied(c);

    //Realize how the Tile realies on the position of a tile since it is stored in a 2D array.
    public Tile Get(Vector2Int c) => tiles[c.x, c.y];
    public void Set(Vector2Int c, Tile t) => tiles[c.x, c.y] = t;

    /// <summary>
    /// When the player clicks the reset button, this method should be called to reset the state of the game to what they had at the start of the round.
    /// </summary>
    /// <returns></returns> <summary>
    /// returns a GridData with the original tile data. This does NOT include UnitData or Positions.
    /// </summary>
    /// <returns></returns>
    public GridData Clone()
    {
        var copy = new GridData(width, height);
        System.Array.Copy(tiles, copy.tiles, tiles.Length);
        return copy;
    }

    public void CopyBack(GridData other)
    {
        System.Array.Copy(other.tiles, tiles, tiles.Length);
    }

}
