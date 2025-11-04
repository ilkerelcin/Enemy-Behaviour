using UnityEngine;

public class EnemyChasingState : IEnemyState
{
    public void EnterState(EnemyManager enemy)
    {
        enemy.anim.SetBool("isChasing", true);
        enemy.anim.SetBool("isAttacking", false);
        enemy.agent.speed = 6f;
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
        else if (!enemy.IsPlayerInSight())
        {
            enemy.SwitchState(new EnemyPatrollingState());
        }

        enemy.agent.isStopped = false;
        enemy.agent.SetDestination(enemy.player.position);
        RotateTowards(enemy, enemy.player.position);
    }

    public void ExitState(EnemyManager enemy) 
    {
        enemy.agent.speed = 4f;
    }

    private void RotateTowards(EnemyManager enemy, Vector3 target)
    {
        Vector3 direction = (target - enemy.transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, rotation, Time.deltaTime * enemy.rotationSpeed);
        }
    }

}
