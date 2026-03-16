using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CowererAnimator : EnemyAnimator
{
    Vector3 oldPos;

    private void Start()
    {
        oldPos = transform.position;
    }

    private void FixedUpdate()
    {
        if (oldPos != transform.position) SetWalking(true);
        else SetWalking(false);

        oldPos = transform.position;
    }

    public virtual void SetCowering(bool val)
    {
        thisAnimator.SetBool("Cowering", val);
    }
    public virtual void SetFleeing(bool val)
    {
        thisAnimator.SetBool("Fleeing", val);
    }
}
