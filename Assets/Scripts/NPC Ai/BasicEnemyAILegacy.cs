using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BasicEnemyAILegacy : MonoBehaviour
{
    NavMeshAgent agent;
    float deathDisappearTimer = 2.5f;
    bool dead = false;
    [SerializeField] GameObject soulPrefab;
    
    // Start is called before the first frame update
    public virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    public virtual void Update()
    {
        if (dead) RunDeathDisappear();
        else RunEnemyAI();
        
    }

    
    public NavMeshAgent Agent()
    {
        return agent;
    }
    
    public virtual void RunEnemyAI()
    {

    }

    // Calculates a new wander position from the starting position
    public void GetNewWanderDestination(Vector3 startPosition, float maxWanderDistance, float distanceMultiplier = 1f)
    {
        float randomX = Random.Range(-maxWanderDistance * distanceMultiplier, maxWanderDistance * distanceMultiplier);
        float randomZ = Random.Range(-maxWanderDistance * distanceMultiplier, maxWanderDistance * distanceMultiplier);
        float x = randomX + startPosition.x;
        float y = startPosition.y;
        float z = randomZ + startPosition.z;

        if (Agent().isActiveAndEnabled) {
            Agent().destination = new Vector3(x, y, z);
        }
    }

    #region Death
    public virtual void Die()
    {
        // If it's already dead, don't die again
        if (dead) return;
        //Turn the NavMeshAgent Off
        agent.enabled = false;
        // Trigger the Death Animation
        if(GetComponent<EnemyAnimator>()) GetComponent<EnemyAnimator>().TriggerDeathAnimation();
        // Drop a Soul!
        if (soulPrefab != null) Instantiate(soulPrefab, transform.position, Quaternion.identity);
        // Set Dead to True so RunDeathDisappear runs, making the object self destroy after deathDisappearTimer
        dead = true;
    }
    public virtual void RunDeathDisappear()
    {
        deathDisappearTimer -= Time.deltaTime;
        if (deathDisappearTimer <= 0) Destroy(gameObject);
    }
    #endregion
}
