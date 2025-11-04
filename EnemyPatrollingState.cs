using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrollingState : IEnemyState
{
    public void EnterState(EnemyManager enemy) 
    { 
        enemy.anim.SetBool("isChasing",false);
        enemy.anim.SetBool("isAttacking", false);
    }

    public void UpdateState(EnemyManager enemy)
    {

        if (!enemy.canMove)
        {
            enemy.agent.velocity = Vector3.zero;
            enemy.agent.isStopped = true;
            return;
        }

        if (enemy.IsPlayerInAttackRange())
        {
            enemy.SwitchState(new EnemyAttackState());
        }
        else if (enemy.IsPlayerInSight())
        {
            enemy.SwitchState(new EnemyChasingState());
        }
        enemy.agent.isStopped = false;

        if (!enemy.walkPointSet)
        {
            Vector3 randomDirection = Random.insideUnitSphere * enemy.walkPointRange;
            randomDirection += enemy.transform.position;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDirection, out hit, enemy.walkPointRange, NavMesh.AllAreas))
            {
                enemy.walkPoint = hit.position;
                enemy.walkPointSet = true;
                enemy.agent.SetDestination(enemy.walkPoint);
            }
        }
        else
        {
            if (Vector3.Distance(enemy.transform.position, enemy.walkPoint) < 0.5f)
            {
                enemy.walkPointSet = false;
            }

            if (enemy.HasStuck()) 
            {
                enemy.walkPointSet = false;
                enemy.ResetStuckTimer();
            }
        }
    }
    public void ExitState(EnemyManager enemy) 
    {
        enemy.anim.SetBool("isChasing", true);
    }
}
