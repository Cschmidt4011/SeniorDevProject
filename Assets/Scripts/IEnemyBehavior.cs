using UnityEngine;
public interface IEnemyBehavior
{
    void TakeTurn(Unit self, GridData grid, FloodFill floodFill, UnitDictionary units);
}