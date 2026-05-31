using UnityEngine;

namespace SynapseRift.Core
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float MoveSpeed = 5f;
        public Vector3 MovementDirection;

        [Header("Manual Aiming")]
        public bool IsAimingAbility;
        public Vector3 AimDirection;

        private void Update()
        {
            HandleMovementInput();
            HandleAbilityInput();
        }

        private void HandleMovementInput()
        {
            // Placeholder for 360-degree joystick input
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            MovementDirection = new Vector3(horizontal, 0, vertical).normalized;

            if (MovementDirection.magnitude > 0.1f)
            {
                transform.position += MovementDirection * MoveSpeed * Time.deltaTime;
                transform.forward = MovementDirection;
            }
        }

        private void HandleAbilityInput()
        {
            // Drag-and-Release Logic Template
            if (Input.GetMouseButtonDown(0)) // Start Drag
            {
                IsAimingAbility = true;
            }

            if (IsAimingAbility)
            {
                // Update AimDirection based on touch/mouse drag relative to character
                UpdateAimVisuals();
            }

            if (Input.GetMouseButtonUp(0) && IsAimingAbility) // Release
            {
                ExecuteAbility();
                IsAimingAbility = false;
            }
        }

        private void UpdateAimVisuals()
        {
            // Show trajectory/indicator
        }

        private void ExecuteAbility()
        {
            Debug.Log($"Ability executed in direction: {AimDirection}");
        }
    }
}
