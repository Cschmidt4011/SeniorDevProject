using System;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType{None,Thwarter, Constrainer, Broker }
public enum PlayerType { None, Brawler, Shooter }


public class Unit
{


    public readonly int  MoveRange;
    public readonly int AttackRange;
    public readonly int Damage;
    public Vector2Int Position;
    public readonly bool IsEnemy, IsStructure;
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

    public Unit(Vector2Int position, int moveRange, int attackRange, int damage, int maxHealth, bool isEnemy, EnemyType type = EnemyType.None, bool isstructure = false, PlayerType playerType = PlayerType.None)
    {
        PlayerType = playerType;
        Position = position;
        MoveRange = moveRange;
        AttackRange = attackRange;
        MaxHealth = maxHealth;
        Health = maxHealth;
        IsEnemy = isEnemy;
        Damage = damage;
        Type = type;
        IsStructure = isstructure;
    }

    public Unit Clone()
    {
        var clone = new Unit(Position, MoveRange, AttackRange, Damage, MaxHealth, IsEnemy, Type, IsStructure, PlayerType);
        clone.AssignId(Id);
        clone.health = health;
        return clone;

    }

    // Only the UnitDict should assign IDs, so it gets a dedicated method
    public void AssignId(int id) => Id = id;

    public void CompleteMove(bool move) => MoveComplete = move;

    public void CompleteAttack(bool attack) => AttackComplete = attack;

    public EnemyType Type {get ; private set; }
    public PlayerType PlayerType {get ; private set; }
}

