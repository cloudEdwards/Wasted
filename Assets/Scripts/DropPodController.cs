using UnityEngine;
using System.Collections;

using cowsins;
using UnityEngine.SceneManagement;

public class DropPodController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform door;
    private Rigidbody playerRb;
    public Transform player;
    private Transform playerParent;
    
    public float dropTime = 2f;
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
        // rb.AddForce(Vector3.down * dropForce, ForceMode.Impulse);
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
        yield return new WaitForSeconds(dropTime);

        rb.isKinematic = false;
        started = false;
        
        StartCoroutine(OpenPodDoor());
    }

    IEnumerator OpenPodDoor()
    {
        float elapsedTime = 0f;
        float duration = 1f; // Door opens in 1 second

        Vector3 originalPos = door.transform.localPosition;
        Vector3 targetPos = originalPos + new Vector3(0, 0, 3); // Move aside

        while (elapsedTime < duration)
        {
            door.transform.localPosition = Vector3.Lerp(originalPos, targetPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        door.transform.localPosition = targetPos;

        // Enable player movement
        EnablePlayer();
    }

    void EnablePlayer()
    {
        player.SetParent(playerParent); // Unparent from pod, and parent back to original
        playerStates.ForceChangeState(playerStates._States.Default()); // enable player FPS controller
        playerRb.isKinematic = false;
    }
}
