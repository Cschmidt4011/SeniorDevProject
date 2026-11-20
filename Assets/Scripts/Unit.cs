using System;
using System.Collections.Generic;
using System.Data;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Unit
{
    public readonly int  MoveRange;
    public Vector2Int Position;
    public readonly bool IsEnemy;
    public int MaxHealth, Id;

    public bool MoveComplete = false;

    public bool AttackComplete = false;

    private int health;
    public int Health
    {
        get => health;
        set => health = Mathf.Clamp(value, 0, MaxHealth);
    }

    public bool IsDead => health <= 0;

    public Unit(Vector2Int position, int moveRange, int maxHealth, bool isEnemy)
    {
        Position = position;
        MoveRange = moveRange;
        MaxHealth = maxHealth;
        Health = maxHealth;
        IsEnemy = isEnemy;
    }

    // Only the UnitDict should assign IDs, so it gets a dedicated method
    public void AssignId(int id) => Id = id;

    public void CompleteMove(bool move) => MoveComplete = move;

    public void CompleteAttack(bool attack) => AttackComplete = attack;
}

