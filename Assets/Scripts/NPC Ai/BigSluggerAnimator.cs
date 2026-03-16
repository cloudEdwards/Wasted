using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigSluggerAnimator : EnemyAnimator
{
    float pullPunchTime = 1.5f;
    float pullPunchTimer = 0;
    bool pullingPunch = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) StartPullingPunch();
        if (Input.GetKeyDown(KeyCode.K)) Attack();
        if(pullingPunch) RunPullPunch();
    }

    void RunPullPunch()
    {
        pullPunchTimer += Time.deltaTime;
        if(pullPunchTimer > pullPunchTime)
        {
            pullPunchTimer -= pullPunchTime;
            thisAnimator.SetTrigger("PullPunch");
        }
    }

    public virtual void StartPullingPunch()
    {
        pullingPunch = true;
        thisAnimator.SetTrigger("PullPunch");
    }
    public virtual void StopPullingPunch()
    {
        thisAnimator.SetTrigger("StopPullingPunch");
        pullingPunch = false;
    }
    public virtual void Attack()
    {
        thisAnimator.SetTrigger("Attack");
        pullingPunch = false;
    }

    public override void TriggerDeathAnimation()
    {
        base.TriggerDeathAnimation();
        pullingPunch = false;
    }
}
