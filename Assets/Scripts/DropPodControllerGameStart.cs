using UnityEngine;
using System.Collections;

using cowsins;
using UnityEngine.SceneManagement;

public class DropPodControllerGameStart : MonoBehaviour
{
    public Rigidbody rb;
    private Rigidbody playerRb;
    public Transform player;
    private Transform playerParent;
    
    public float dropForce = 10f;
    public float accelForce = 2f;
    public float brakeForce = 500f;
    public float deployHeight = 50f;

    private bool started = false;
    private Vector3 velocity;

    private PlayerStates playerStates;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody>();
        playerParent = player.transform.parent;
    
        playerStates = player.GetComponent<PlayerStates>();
        playerStates.ForceChangeState(playerStates._States.CutsceneLook());

        rb.isKinematic = true;
        playerRb.isKinematic = true;
        player.SetParent(rb.gameObject.transform); // parent to the pod

        
        velocity = Vector3.down * dropForce; 
        StartCoroutine(DropSequence());
    }

    void FixedUpdate()
    {
        if (started) {
            velocity += Vector3.down * accelForce;
            // Simulate movement like an impulse over time
            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
            playerRb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
        }
    }

    IEnumerator DropSequence()
    {
        yield return new WaitForSeconds(10f); // Simulate countdown
        
        // Apply downward force (mimicking orbital drop)
        // rb.AddForce(Vector3.down * dropForce, ForceMode.Impulse);
        // playerRb.AddForce(Vector3.down * dropForce, ForceMode.Impulse);

        started = true;


        // Simulate descent
        // yield return new WaitForSeconds(3f);

        // // Deploy braking thrusters
        // rb.AddForce(Vector3.up * brakeForce, ForceMode.Impulse);

        // yield return new WaitForSeconds(1f);

        // Land and stop movement
        // rb.velocity = Vector3.zero;
        // rb.isKinematic = true;


        // Open the door after impact
        yield return new WaitForSeconds(5f);
        Debug.Log("open door AAAAAARRRRRRGGGGRRRRRRR");
        
        LoadLevel();
    }

    void LoadLevel()
    {
        SceneManager.LoadScene("Wastelands");
    }
}
