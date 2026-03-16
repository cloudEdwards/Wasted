using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimator : BasicAnimator
{
    public virtual void SetWalking(bool val)
    {
        thisAnimator.SetBool("Walking", val);
    }

    public virtual void TriggerGotHit()
    {
        thisAnimator.SetTrigger("GotHit");
    }
}

