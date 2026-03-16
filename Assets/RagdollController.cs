using UnityEngine;

public class RagdollController : MonoBehaviour
{
    public Rigidbody[] bodyRigidbodies;
    public Collider[] bodyColliders;
    public Animator animator;

    private void Start()
    {
        // Start with the ragdoll disabled
        SetRagdoll(false);
    }

    // Method to enable/disable ragdoll physics
    public void SetRagdoll(bool isEnabled)
    {
        // Enable or disable rigidbodies and colliders
        foreach (var rb in bodyRigidbodies)
        {
            rb.isKinematic = !isEnabled; // Set to kinematic if ragdoll is off
        }

        foreach (var col in bodyColliders)
        {
            col.enabled = isEnabled; // Enable colliders for ragdoll, disable otherwise
        }

        // Disable Animator when ragdoll is enabled
        if (animator != null)
        {
            animator.enabled = !isEnabled;
        }
    }

    // You can trigger this to start the ragdoll when the enemy is hit
    public void TriggerRagdoll()
    {
        SetRagdoll(true);
    }
}
