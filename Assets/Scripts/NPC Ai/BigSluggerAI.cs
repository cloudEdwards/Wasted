// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class BigSluggerAI : BasicEnemyAI
// {
//     enum BigSluggerState { Idle, Threatening, Swinging, Dead }
//     BigSluggerState aiState = BigSluggerState.Idle;

//     [SerializeField] GameObject attackCollider;
//     [SerializeField] float attackDistance = 5;

//     float threatenDistance = 10;

//     public override void Start()
//     {
//         base.Start();
//         threatenDistance = GetComponent<SphereCollider>().radius;
//         attackCollider.SetActive(false);
//     }
//     public override void RunEnemyAI()
//     {
//         switch (aiState)
//         {
//             case BigSluggerState.Idle:
//                 RunIdle();
//                 break;
//             case BigSluggerState.Threatening:
//                 RunThreatening();
//                 break;
//             case BigSluggerState.Swinging:
//                 RunSwinging();
//                 break;
//             case BigSluggerState.Dead:

//                 break;
//         }
//     }

//     #region Idle
//     void TriggerIdle()
//     {
//         aiState = BigSluggerState.Idle;
//         GetComponent<BigSluggerAnimator>().StopPullingPunch();
//     }
//     void RunIdle()
//     {
//         LookAtMyro();
//     }
//     #endregion

//     #region Threatening
//     void TriggerThreatening()
//     {
//         aiState = BigSluggerState.Threatening;
//         GetComponent<BigSluggerAnimator>().StartPullingPunch();
//     }
//     void RunThreatening()
//     {
//         LookAtMyro();
//         if (Vector3.Distance(MyroController.instance.transform.position, transform.position) < attackDistance)
//             TriggerSwing();
//     }
//     #endregion

//     #region Swinging
//     void TriggerSwing()
//     {
//         aiState = BigSluggerState.Swinging;
//         GetComponent<BigSluggerAnimator>().Attack();
        
//     }
//     void RunSwinging()
//     {
//         if(GetComponent<BigSluggerAnimator>().thisAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < .25f)
//         {
//             LookAtMyro();
//         }
//         else attackCollider.SetActive(true);
//         if (GetComponent<BigSluggerAnimator>().thisAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
//         {
//             attackCollider.SetActive(false);
//             if (Vector3.Distance(MyroController.instance.transform.position, transform.position) < threatenDistance)
//             {
//                 TriggerThreatening();
//             }
//             else {
//                 TriggerIdle();
//             }
//         }
//     }
//     #endregion

//     #region Dead
//     public override void Die()
//     {
//         base.Die();
//         aiState = BigSluggerState.Dead;
//     }
//     #endregion

//     #region Utility
//     void LookAtMyro()
//     {
//         Vector3 lookPosition = Vector3.zero;
//         lookPosition.x = MyroController.instance.transform.position.x;
//         lookPosition.y = transform.position.y;
//         lookPosition.z = MyroController.instance.transform.position.z;
//         transform.LookAt(lookPosition);
//     }

//     private void OnTriggerEnter(Collider other)
//     {
//         if(other.tag == "Player")
//         {
//             if (aiState == BigSluggerState.Idle) TriggerThreatening();
//         }
//     }

//     private void OnTriggerExit(Collider other)
//     {
//         if(other.tag == "Player")
//         {
//             if (aiState == BigSluggerState.Threatening) TriggerIdle();
//         }
//     }
//     #endregion
// }
