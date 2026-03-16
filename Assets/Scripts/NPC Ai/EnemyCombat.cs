using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : CombatInteractionEntity
{
    public override void HitByCharge()
    {
        TakeDamage(1);
    }

    public override void HitByFireBreath()
    {
        TakeDamage(1);
    }

    public override void HitByFireBall()
    {
        TakeDamage(1);
    }

    public override void Die()
    {
        base.Die();
        GetComponent<BasicEnemyAI>().Die();
    }
}
