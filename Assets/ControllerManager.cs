using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerManager : MonoBehaviour
{
    [SerializeField] GameObject playerController;
    [SerializeField] GameObject vehicleController;
    private bool isDriving = false;
    private float timerTime = 500f;
    private float timer = 0f;

    private void OnTriggerStay(Collider other) {

        if (isDriving) {
            if (timer >= timerTime) {
                Debug.Log("Press E to Exit vehicle");
            } else {
                timer ++;
            }
            
        } else {
            timer = 0f;
            // Debug.Log("Press E to Enter vehicle");
        }
        
        if (! isDriving && other.gameObject.CompareTag("Player") && Input.GetKeyDown(KeyCode.E)) {
            isDriving = true;
            Debug.Log("Entering vehicle");
            playerController.SetActive(false);
            playerController.transform.SetParent(vehicleController.transform);
            vehicleController.SetActive(true);
        } else if (isDriving && timer >= timerTime && Input.GetKeyDown(KeyCode.E)) {
            isDriving = false;
            Debug.Log("Exiting vehicle");
            playerController.SetActive(true);
            playerController.transform.SetParent(null);
            vehicleController.SetActive(false);
        }
    }
}
