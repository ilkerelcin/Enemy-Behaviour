using UnityEngine;

public class EnemyAttackState : IEnemyState
{
    private float lastAttackTime;

    private float attackRangeDelay = 0.75f; 




    public void EnterState(EnemyManager enemy)
    {
        enemy.isAttacking = false;
        enemy.anim.SetBool("isAttacking", true);
        enemy.anim.SetBool("isChasing", true);

    }

    public void UpdateState(EnemyManager enemy)
    {
        

        enemy.agent.isStopped = true;
        enemy.agent.velocity = Vector3.zero;

        if (!enemy.canMove)
        {
            enemy.agent.velocity = Vector3.zero;
            enemy.agent.isStopped = true;
            return;
        }

        if (!enemy.IsPlayerInAttackRange())
        {
            // Menzilden çýktýysa zaman sýfýrla
            enemy.timeEnteredAttackRange = -1f;
            enemy.SwitchState(new EnemyChasingState());
            return;
        }

        // Eðer menzile yeni girdiyse, zamaný kaydet
        if (enemy.timeEnteredAttackRange < 0f)
        {
            enemy.timeEnteredAttackRange = Time.time;
        }

        // Oyuncuya dön
        Vector3 direction = (enemy.player.position - enemy.transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, Time.deltaTime * enemy.rotationSpeed);

        // Gerekli bekleme süresi dolduysa saldýr
        if (!enemy.isAttacking &&
            Time.time - enemy.timeEnteredAttackRange >= attackRangeDelay &&
            Time.time - lastAttackTime >= enemy.attackDelay)
        {
            enemy.isAttacking = true;
            lastAttackTime = Time.time;
            Attack(enemy);
        }
    }

    private void Attack(EnemyManager enemy)
    {

        /*PlayerController player = enemy.player.GetComponent<PlayerController>();
        if (player != null)
        {
            player.PlayerTakeDamage(enemy.damageAmount);
        } */

        enemy.Invoke(nameof(enemy.ResetAttack), enemy.attackDelay);
    }

    public void ExitState(EnemyManager enemy)
    {
    }
}
