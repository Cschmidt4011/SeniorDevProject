using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// This class acts seperately from the to prevent clutter and to streamline Unit Manipulation. It heavily uitilizes the GridData class as the tiles dictionary must be updated to ensure synced positions and previews. 
/// It holds a dictionary storing the units and handles the assignment of Ids.
/// </summary>
public class UnitDictionary
{
    private readonly GridData grid;
    private readonly Dictionary<int, Unit> units = new Dictionary<int, Unit>();
    private int nextID = 1;

    public UnitDictionary(GridData grid)
    {
        this.grid = grid;
    }

    public IEnumerable<Unit> GetAll => units.Values;

    //Essential function, Assigns the tiles ID at the same time, If they aren't in sync. The units wont move in the same fashion.
    //Can see it works in two parts.
    public void AddUnit(Unit unit)
    {
        //Unit Assignment
        unit.AssignId(nextID);
        units.Add(nextID, unit);
        nextID++;

        //Tile Assignment
        var tile = grid.Get(unit.Position);
        tile.occupantID = unit.Id;
        grid.Set(unit.Position, tile);
        
    }

    public Unit GetUnit(int id) => units[id];

    public bool MoveUnit(int id, Vector2Int destination)
    {
        if(!units.TryGetValue(id, out Unit unit)) return false;
        if (!grid.CanEnter(destination)) return false;

        //Tile management is very important here, Otherwise they wont be able to control the unit at the new position as the tile will be attached to an old position.
        //Since a Tile is never actually changed for the most part other than initalization, you must set their occupantID's manually by grabbing the tile at the location.
        var oldTile = grid.Get(unit.Position);
        oldTile.occupantID = 0;
        grid.Set(unit.Position, oldTile);
        
        var destTile = grid.Get(destination);
        destTile.occupantID = id;
        grid.Set(destination, destTile);

        unit.Position = destination;
        unit.MoveComplete = true;
        return true;
    }

    public bool AttackUnit(int aId, int eID)
    {
        if(!units.TryGetValue(aId, out Unit initiator)) return false;
        if(!units.TryGetValue(eID, out Unit victim)) return false;

        victim.Health = victim.Health - initiator.Damage;
        Debug.Log(victim.Health);
        initiator.AttackComplete = true;
        return true;

    }

    public bool PushUnit(int id, Vector2Int dir)
    {
        if (!units.TryGetValue(id, out Unit unit)) return false;
        Vector2Int dest = unit.Position + dir;

        if (grid.CanEnter(dest)) return MoveUnit(id, dest);
        unit.Health -= 1;

        if (grid.InBounds(dest) && units.TryGetValue(grid.Get(dest).occupantID, out Unit hit))
        hit.Health -= 1;

        return false;
    }

    public void RemoveUnit(int id)
    {
        if(!units.TryGetValue(id, out Unit unit)) return;

        //unit.Position is just for referencing the X and Y so we can access the tile at that position.
        var tile = grid.Get(unit.Position);
        tile.occupantID = 0;
        grid.Set(unit.Position, tile);


        units.Remove(id);
        
    }

    public void ResetActions(int id)
    {
        units[id].AttackComplete = false;
        units[id].MoveComplete = false;
    }

    public UnitDictionary Clone()
    {
        var copy = new UnitDictionary(grid);
        copy.nextID = nextID;
        foreach(var unit in units)
        {
            copy.units[unit.Key] = unit.Value.Clone();
        }
        return copy;
    }

    public void CopyBack(UnitDictionary Copy)
    {
        units.Clear();

        foreach (var keyValuePair in Copy.units)
        {
            units[keyValuePair.Key] = keyValuePair.Value.Clone();
        }

        nextID = Copy.nextID;

    }

    public bool TryGetUnit(int id, out Unit unit) => units.TryGetValue(id, out unit);
    
}
