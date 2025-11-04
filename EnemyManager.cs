using INab.Common;
using Newtonsoft.Json;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    public int EnemyHealth;
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    public float sightRange, attackRange;
    public float sightAngle;
    public float walkPointRange;

    public float damageAmount;
    public float attackDelay;
    [HideInInspector]public  float rotationSpeed = 5f;

    private float damagePauseDuration = 1f;
    public float timeEnteredAttackRange = 0f;
    public bool canMove = true;

    private Vector3 lastPosition;
    private float stuckTimer;



    [HideInInspector] public bool isAttacking = false;
    [HideInInspector] public Vector3 walkPoint;
    [HideInInspector] public bool walkPointSet;

    public Animator anim;

    private IEnemyState currentState;


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player").transform;
        SwitchState(new EnemyPatrollingState());
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(IEnemyState newState)
    {
        currentState?.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    public bool IsPlayerInSight()
    {
        Vector3 direction = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, direction);
        return direction.magnitude <= sightRange && angle < sightAngle;
    }

    public bool IsPlayerInAttackRange()
    {
        Vector3 direction = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, direction);
        return direction.magnitude <= attackRange && angle < sightAngle;
    }

    public void ResetAttack() => isAttacking = false;

    public void EnemyTakeDamage(int damageAmount)
    {
        EnemyHealth -= damageAmount;

        anim.SetTrigger("damageTrigger");

        canMove = false;
        StartCoroutine(ResumeMovementAfterDamage());

        if (!(currentState is EnemyChasingState))
        {
            SwitchState(new EnemyAlertState());
        }

        if (EnemyHealth <= 0)
        {
            EnemyDeath();
        }
    }
    private IEnumerator ResumeMovementAfterDamage()
    {
        yield return new WaitForSeconds(damagePauseDuration);
        canMove = true;
    }
    

    public void AlertFromProjectile()
    {
        if (!(currentState is EnemyChasingState))
        {
            SwitchState(new EnemyAlertState());
        }
    }

    public void EnemyDeath()
    {

        canMove = false; 
        agent.velocity = Vector3.zero;
        agent.isStopped = true;

        anim.SetTrigger("deadTrigger");
        GetComponent<Collider>().enabled = false;
        this.enabled = false;
        Destroy(gameObject,3f);
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 forwardDirection = transform.forward;
        float angle = sightAngle;
        float range = sightRange;
        int numRays = 30;

        for (int i = -numRays / 2; i < numRays / 2; i++)
        {
            float currentAngle = i * (angle / (numRays / 2));
            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            Vector3 direction = rotation * forwardDirection;
            Gizmos.DrawRay(transform.position, direction * range);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

    public bool HasStuck()
    {
        if (Vector3.Distance(transform.position, lastPosition) < 0.1f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > 2f) return true;
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = transform.position;
        return false;
    }

    public void ResetStuckTimer()
    {
        stuckTimer = 0f;
    }
}
