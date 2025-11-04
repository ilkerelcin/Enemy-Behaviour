using UnityEngine;

public interface IEnemyState 
{
    void EnterState(EnemyManager enemy);
    void UpdateState(EnemyManager enemy);
    void ExitState(EnemyManager enemy);
}
