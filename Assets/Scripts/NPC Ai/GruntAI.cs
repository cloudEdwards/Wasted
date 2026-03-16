using UnityEngine;

public class GruntAI : BasicEnemyAI
{
    public override void RunAggro()
    {
        base.RunAggro();
        
        // If grunt's health is low, 50% chance to flee
        if (health / 100f < fleeHealthThreshold && Random.value > 0.5f)
            TriggerFlee();
        
        // Attack player
        ShootAtPlayer();
    }

    void ShootAtPlayer()
    {
        Debug.Log("Grunt is shooting!");
    }
}
