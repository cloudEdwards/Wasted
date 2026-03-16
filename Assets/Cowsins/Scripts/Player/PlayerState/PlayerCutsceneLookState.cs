using UnityEngine;

namespace cowsins
{
    public class PlayerCutsceneLookState : PlayerBaseState
    {
        public PlayerCutsceneLookState(PlayerStates currentContext, PlayerStateFactory playerStateFactory)
            : base(currentContext, playerStateFactory) { }

        private PlayerMovement player;
        private PlayerStats stats;
        private Rigidbody rb;
        private UIController uiController;

        public override void EnterState()
        {
            player = _ctx.GetComponent<PlayerMovement>();
            stats = _ctx.GetComponent<PlayerStats>();
            rb = _ctx.GetComponent<Rigidbody>();
            uiController = GameObject.FindObjectOfType<UIController>(); // Find UIController in the scene

            // Disable movement
            rb.velocity = Vector3.zero;
            // rb.isKinematic = true;
            // player.enabled = false;

            // Disable taking damage
            if (stats != null)
            {
                stats.enabled = false;
            }

            // Hide UI by disabling UIController
            if (uiController != null)
            {
                uiController.gameObject.SetActive(false);
            }
        }

        public override void UpdateState()
        {
            HandleLook();
            // CheckSwitchState();
        }

        public override void FixedUpdateState() { }

        public override void ExitState()
        {
            // Re-enable movement
            // rb.isKinematic = false;
            // player.enabled = true;

            // Enable taking damage again
            if (stats != null)
            {
                stats.enabled = true;
            }

            // Show UI by enabling UIController
            if (uiController != null)
            {
                uiController.gameObject.SetActive(true);
            }
        }

        public override void CheckSwitchState()
        {
            // If drop pod sequence is done, return to Default FPS state
            if (DropPodSequence.isFinished)
            {
                SwitchState(_factory.Default());
            }
        }

        void HandleLook()
        {
            player.Movement(false); // disable movement
            player.Look(); // Keep first-person camera active
        }
    }
}
