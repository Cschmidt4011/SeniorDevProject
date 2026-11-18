using System.Collections.Generic;
using UnityEngine;

public enum Terrain { Empty, Wall, Blocked }
    //Costs

public struct Tile
{
    public Terrain terrain;
    public int occupantID;
}

public class GridData
{
    //Width and Height of the grid...
    public readonly int width, height;
    //Starts a 2D array of the tile meaning that it works on an X and Y axis. It literally has a Tic Tac Toe board.
    private Tile[,] tiles; 


    //Quick References for directions, When we call our GridData constructor it will cycle through this in order to find the distance for each neighbor...
    private static readonly Vector2Int[] Dirs =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };


    //GridData constructor
    public GridData(int w, int h)
    {
        width = w;
        height = h;
        tiles = new Tile[width, height];
    }

    public bool InBounds(Vector2Int c) =>
        c.x >= 0 && c.x < width && c.y >= 0 && c.y < height;

    public Tile Get(Vector2Int c) => tiles[c.x, c.y];
    public void Set(Vector2Int c, Tile t) => tiles[c.x, c.y] = t;

    public IEnumerable<Vector2Int> Neighbors(Vector2Int c)
    {
        foreach (var d in Dirs)
            if (InBounds(c + d)) yield return c + d;
    }

    public bool IsBlocked(Vector2Int c) => tiles[c.x, c.y].terrain == Terrain.Blocked;



    /*
        When our player is thinking about a move this button should be used to remember tile data and to remember where the units are.
        This Copies our Tiles Value
        */
    public GridData Clone()
    {
        var copy = new GridData(width, height);
        System.Array.Copy(tiles, copy.tiles, tiles.Length);
        return copy;
    }

}
