using System.Collections.Generic;
using UnityEngine;

public enum GamePlan { Locked, Tracking, Containing}

/// <summary>
/// EnemyPlan makes sure that the data witin the unit type matches the Enum. Another way of streamlining 
/// </summary>
public class EnemyPlan
{
    public GamePlan mode {get ; private set;}
    public int AttackerID{get ; private set;}
    public int TargetID{get ; private set;}
    public List<Vector2Int> Offsets{get ; private set;}
    public int Damage;
    public Vector2Int PushDirection{get; private set;}
    //Absolute grid cells locked in when the plan is made (used by Containing). Unlike Offsets, these don't move with anyone.
    public List<Vector2Int> TargetTiles{get ; private set;} = new List<Vector2Int>();

    public static EnemyPlan Containing (int attackerid, int targetid, List<Vector2Int> targettiles, Vector2Int pushdirection, int damage)
    {
        return new EnemyPlan
        {
            mode = GamePlan.Containing, AttackerID = attackerid, TargetID = targetid, TargetTiles = targettiles,
            Offsets = new List<Vector2Int>(), Damage = damage, PushDirection = pushdirection
        };
    }

    public static EnemyPlan Locked (int attackerid, List<Vector2Int> offsets, Vector2Int pushdirection, int damage)
    {
        return new EnemyPlan
        {
            mode = GamePlan.Locked, AttackerID = attackerid, Offsets = offsets, Damage = damage, PushDirection = pushdirection
        };
    }

    public static EnemyPlan Tracking (int attackerid, int targetid, int damage)
    {
        return new EnemyPlan
        {
            mode = GamePlan.Tracking, AttackerID = attackerid , TargetID = targetid, Damage = damage, Offsets = new List<Vector2Int>()
        };
    }

    public void SetTargetTiles(List<Vector2Int> tiles) => TargetTiles = tiles;

    public EnemyPlan Clone()
    {
        return new EnemyPlan
        {
            mode = this.mode, AttackerID = this.AttackerID, TargetID = this.TargetID,
            Offsets = new List<Vector2Int>(Offsets),
            TargetTiles = new List<Vector2Int>(TargetTiles),
            Damage = this.Damage, PushDirection = this.PushDirection
        };
    }


}