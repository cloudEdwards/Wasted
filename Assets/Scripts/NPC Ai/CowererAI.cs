// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class CowererAI : BasicEnemyAI
// {
//     enum CowererState { Wandering, Fleeing, Cowering }
//     CowererState aiState = CowererState.Wandering;

//     // Wander State Variables
//     [SerializeField] float maxWanderDistance = 6;
//     Vector3 startPosition;

//     // Flee State Variables
//     [SerializeField] GameObject fleePosition;

//     // Cower State Variables
//     // ---

//     public override void Start()
//     {
//         base.Start();

//         startPosition = transform.position;
//         GetNewWanderDestination(startPosition, maxWanderDistance);
//     }

//     public override void RunEnemyAI()
//     {
//         switch (aiState)
//         {
//             case CowererState.Wandering:
//                 RunWander();
//                 break;
//             case CowererState.Fleeing:
//                 RunFlee();
//                 break;
//             case CowererState.Cowering:

//                 break;
//         }
//     }

//     #region Wandering
//     void RunWander()
//     {
//         Vector3 checkposition = new Vector3(Agent().destination.x, 
//                                             transform.position.y, 
//                                             Agent().destination.z);

//         if (Vector3.Distance(transform.position, checkposition) < 1f) 
//             GetNewWanderDestination(startPosition, maxWanderDistance);
//     }

//     // Calculates a new wander position from the starting position
//     void GetNewWanderDestination()
//     {
//         float randomX = Random.Range(-maxWanderDistance, maxWanderDistance);
//         float randomZ = Random.Range(-maxWanderDistance, maxWanderDistance);
//         float x = randomX + startPosition.x;
//         float y = startPosition.y;
//         float z = randomZ + startPosition.z;
//         Agent().destination = new Vector3(x, y, z);
//     }
//     #endregion

//     #region Fleeing
//     void TriggerFlee()
//     {
//         aiState = CowererState.Fleeing;

//         Agent().speed = Agent().speed * 2;
//         GetComponent<CowererAnimator>().SetFleeing(true);
//         Agent().SetDestination(fleePosition.transform.position);
//     }

//     void RunFlee()
//     {
//         if (Vector3.Distance(transform.position, Agent().destination) < 1) TriggerCower();
//     }
//     #endregion

//     #region Cowering
//     void TriggerCower()
//     {
//         aiState = CowererState.Cowering;
//         GetComponent<CowererAnimator>().SetCowering(true);
//     }
//     #endregion

//     private void OnTriggerEnter(Collider other)
//     {
//         if(other.tag == "Player")
//         {
//             switch (aiState)
//             {
//                 case CowererState.Wandering:
//                     TriggerFlee();
//                     break;
//             }
//         }
//     }
// }
