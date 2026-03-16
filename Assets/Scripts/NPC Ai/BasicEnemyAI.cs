using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { Idle, Patrolling, Aggro, TakingCover, Fleeing, Dead }

public enum Difficulty { Easy, Normal, Heroic, Legendary }

[RequireComponent(typeof(NavMeshAgent))]
public class BasicEnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public EnemyState currentState = EnemyState.Idle;
    public Difficulty difficulty = Difficulty.Normal; // Controlled by player settings
    public float sightRange = 20f;
    public float coverSearchRadius = 10f;
    public float fleeHealthThreshold = 0.3f; // Percentage of HP before fleeing
    public float patrolRange = 15f;
    
    [Header("AI Components")]
    protected NavMeshAgent agent;
    protected Transform player;
    protected bool isDead = false;
    protected float health = 100;

    public virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public virtual void RunEnemyAI() {}

    public virtual void Update()
    {
        if (isDead) return;

        switch (currentState)
        {
            case EnemyState.Idle:
                Debug.Log("Idling");
                RunIdle();
                break;
            case EnemyState.Patrolling:
                Debug.Log("Patrolling");
                RunPatrolling();
                break;
            case EnemyState.Aggro:
                Debug.Log("Aggro");
                RunAggro();
                break;
            case EnemyState.TakingCover:
                Debug.Log("Taking Cover!");
                RunTakingCover();
                break;
            case EnemyState.Fleeing:
                Debug.Log("Fleeing");
                RunFleeing();
                break;
            case EnemyState.Dead:
                break;
        }
    }

    #region Idle & Patrol
    protected virtual void RunIdle()
    {
        if (PlayerInSight()) TriggerAggro();
        else if (Random.value < 0.01f) // Small chance to start patrolling
            TriggerPatrol();
    }

    protected virtual void TriggerIdle()
    {
        currentState = EnemyState.Idle;
    }

    protected virtual void TriggerPatrol()
    {
        currentState = EnemyState.Patrolling;
        SetNewPatrolDestination();
    }

    protected virtual void RunPatrolling()
    {
        if (PlayerInSight()) TriggerAggro();
        else if (agent.remainingDistance < 1f) TriggerIdle();
    }

    protected void SetNewPatrolDestination()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * patrolRange;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, patrolRange, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }
    #endregion

    #region Aggro
    protected virtual void TriggerAggro()
    {
        currentState = EnemyState.Aggro;
    }

    public virtual void RunAggro()
    {
        agent.SetDestination(player.position);
        if (health / 100f < fleeHealthThreshold) TriggerFlee();
        if (NeedsCover()) TriggerTakingCover();
    }
    #endregion

    #region Taking Cover
    protected virtual bool NeedsCover() => Random.value < 0.3f; // 30% chance to take cover

    protected virtual void TriggerTakingCover()
    {
        currentState = EnemyState.TakingCover;
        Vector3 coverPos = FindCoverPosition();
        if (coverPos != Vector3.zero) agent.SetDestination(coverPos);
    }

    protected virtual void RunTakingCover()
    {
        if (agent.remainingDistance < 1f) TriggerAggro();
    }

    protected virtual Vector3 FindCoverPosition()
    {
        Collider[] coverObjects = Physics.OverlapSphere(transform.position, coverSearchRadius);
        Transform bestCover = null;
        Vector3 bestPosition = Vector3.zero;
        float bestDistance = Mathf.Infinity;

        foreach (var obj in coverObjects)
        {
            if (!obj.CompareTag("Cover")) continue;

            Vector3 coverPos = obj.transform.position;
            Vector3 dirToPlayer = (player.position - coverPos).normalized;
            Vector3 behindCoverPos = coverPos - (dirToPlayer * 2.0f); // Move behind cover

            // Ensure position is on NavMesh and reachable
            NavMeshHit hit;
            if (!NavMesh.SamplePosition(behindCoverPos, out hit, 2f, NavMesh.AllAreas)) continue;

            // Check if AI can pathfind to the cover spot
            if (!CanReachPosition(hit.position)) continue;

            float distToCover = Vector3.Distance(transform.position, coverPos);
            if (distToCover < bestDistance)
            {
                bestDistance = distToCover;
                bestCover = obj.transform;
                bestPosition = hit.position;
            }
        }

        return bestCover != null ? bestPosition : Vector3.zero;
    }

    private bool CanReachPosition(Vector3 position)
    {
        NavMeshPath path = new NavMeshPath();
        agent.CalculatePath(position, path);
        return path.status == NavMeshPathStatus.PathComplete;
    }

    #endregion

    #region Fleeing
    protected virtual void TriggerFlee()
    {
        currentState = EnemyState.Fleeing;
        Vector3 fleeDirection = (transform.position - player.position).normalized * patrolRange;
        agent.SetDestination(transform.position + fleeDirection);
    }

    protected virtual void RunFleeing()
    {
        if (agent.remainingDistance < 1f) TriggerIdle();
    }
    #endregion

    #region Death
    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;
        health -= damage;
        if (health <= 0) Die();
    }

    public virtual void Die()
    {
        isDead = true;
        agent.enabled = false;
        Destroy(gameObject, 2f);
        currentState = EnemyState.Dead;
    }
    #endregion

    #region Utility
    protected bool PlayerInSight()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.position) < sightRange;
    }
    #endregion

     #region Debug Visualization
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightRange); // Sight range visualization

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, patrolRange); // Patrol range visualization

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, coverSearchRadius); // Cover search radius visualization
    }
    #endregion
}
