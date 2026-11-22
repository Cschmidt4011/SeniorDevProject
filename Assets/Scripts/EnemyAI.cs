using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class EnemyAI
{
    private readonly GridData Grid;
    private readonly FloodFill FloodFill;
    private readonly UnitDictionary Units;

    public EnemyAI(GridData grid, FloodFill floodFill, UnitDictionary units)
    {
        Grid = grid;
        FloodFill = floodFill;
        Units = units;
    }

    public void EnactEnemyTurn()
    {
        var enemies = new List<Unit>();
        foreach(Unit u in Units.GetAll)
        {
            if(u.IsEnemy) enemies.Add(u);
        }

        foreach(var enemy in enemies)
        {
            GetBehavior(enemy.Type).TakeTurn(enemy, Grid, FloodFill, Units);
        }
    }

    IEnemyBehavior GetBehavior(EnemyType type)
    {
        switch (type)
        {
            default: return new Thwarter();
        }

    }
}