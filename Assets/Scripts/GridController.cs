using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject objectToPlace;

    private GridData grid;

    public FloodFill floodFill;
    public float gridSize = 1f;
    public int gridWidth = 8;
    public int gridHeight = 8;
    public LayerMask groundMask = ~0;




    private Dictionary<Vector2Int, int> reachable = new Dictionary<Vector2Int, int>();



    private Vector2Int hoveredCell;
    private bool hasValidHover;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = new GridData(gridWidth, gridHeight);
        floodFill = new FloodFill(grid);

        // test wall: expect 22 reachable from (3,3) with range 3
        grid.Set(new Vector2Int(4, 3), new Tile { terrain = Terrain.Blocked });

    }

    // Update is called once per frame
    void Update()
    {

        CheckPosition();

        if (hasValidHover && Mouse.current.leftButton.wasPressedThisFrame)
        {
            reachable = floodFill.GetReachable(hoveredCell, 3);
        }
        
    }

    //Some function to convert Vector3 to Vector2Ints...
    Vector2Int WorldToCell(Vector3 p) =>
        new Vector2Int(Mathf.RoundToInt(p.x / gridSize), Mathf.RoundToInt(p.z / gridSize));

    Vector3 CellToWorld(Vector2Int c) =>
        new Vector3(c.x * gridSize, 0f, c.y * gridSize);

    void CheckPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        
        hasValidHover = false;
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask)) return;

        Vector2Int cell = WorldToCell(hit.point);
        if (!grid.InBounds(cell)) return;

        hoveredCell = cell;
        hasValidHover = true;

    }

        void OnDrawGizmos()
    {
        // grid outlines (visible even before pressing Play)
        for (int x = 0; x < gridWidth; x++)
            for (int y = 0; y < gridHeight; y++)
            {
                var c = new Vector2Int(x, y);
                bool blocked = grid != null && grid.IsBlocked(c);
                Gizmos.color = blocked ? new Color(1f, 0f, 0f, 0.6f) : new Color(1f, 1f, 1f, 0.3f);
                Gizmos.DrawWireCube(CellToWorld(c) + Vector3.up * 0.02f,
                                    new Vector3(gridSize, 0.01f, gridSize));
            }

        // reachable tiles
        if (reachable == null) return;
        Gizmos.color = new Color(0f, 0.6f, 1f, 0.5f);
        foreach (var pair in reachable)
            Gizmos.DrawCube(CellToWorld(pair.Key) + Vector3.up * 0.05f,
                            new Vector3(gridSize * 0.9f, 0.05f, gridSize * 0.9f));
    }


}
