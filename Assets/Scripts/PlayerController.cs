using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Controls"), Tooltip("This controls how fast the Player can move.")]
    public float playerSpeed = 5.0f;
    public float rotationSpeed = 10.0f;

    [Tooltip("This controls how fast the Player is pulled down to the ground.")]
    public float gravityValue = Physics.gravity.y;

    [Tooltip("This should be the Character Controller attached to the Player.")]
    public CharacterController controller;
    private Vector3 playerVelocity;

    public float playerDashSpeed;
    public float playerDashLength;
    
    public float maxEnemyViewDistance;

    [Header("Input Actions")]
    public InputActionReference moveAction;
    public InputActionReference dashAction;
    public InputActionReference focusAction;

    public float cameraAngleOffset;

    bool isDashing;
    Vector3 dashDirection;

    Transform targetObject;

    private void OnEnable() 
    {
        /// READ THIS WHEN ADDING NEW INPUTS!
        /// This is the requirements for Inputs via the Input action system.
        /// When creating a new InputActionReference, you should enable it here

        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        /// READ THIS WHEN ADDING NEW INPUTS!
        /// This is the requirements for Inputs via the Input action system.
        /// When creating a new InputActionReference, you should disable it here

        moveAction.action.Disable();
    }

    void Update()
    {
        // Read input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        // INFO: Added an additional axis to movement
        Vector3 move = new Vector3(input.x, 0, input.y);
        // INFO: Here, we apply a rotation to the movement direction. This is to account for the camera offset.
        move = Quaternion.AngleAxis(cameraAngleOffset, Vector3.up) * move;

        UpdateRotation(move);
        UpdateMovement(move);
    }

    void UpdateMovement(Vector3 move)
    {
        // Apply gravity
        playerVelocity.y += gravityValue * Time.deltaTime;

        if (controller.isGrounded && playerVelocity.y < 0)
        {
            // This assists the Player when walking down a ramp to make sure they stay "Glued" to the ramp.
            // Increase this number to amplify that effect as needed :)
            playerVelocity.y = -2f;
        }
        
        /// TASK:
        /// Write a brief breakdown for what this line means/does. YES, you can Google it. YES, you can talk to people.
        // Dashing
        if (dashAction.action.WasPressedThisFrame() && !isDashing && move != Vector3.zero)
        {
            dashDirection = move;
            StartCoroutine(DashRoutine());
        }

        move = Vector3.ClampMagnitude(move, 1f);

        if (!isDashing)
        {
            // Combine horizontal and vertical movement
            Vector3 finalMove = (move * playerSpeed) + (playerVelocity.y * Vector3.up);
            controller.Move(finalMove * Time.deltaTime);
        }
        else
        {
            Vector3 finalMove = (dashDirection * playerDashSpeed) + (playerVelocity.y * Vector3.up);
            controller.Move(finalMove * Time.deltaTime);
        }
    }

    void UpdateRotation(Vector3 move)
    {
        if (focusAction.action.WasPressedThisFrame())
        {
            targetObject = FindNearestEnemyInRange();
        }
        else if (focusAction.action.WasReleasedThisFrame())
        {
            targetObject = null;
        }

        if (focusAction.action.inProgress && targetObject == null)
        {
            targetObject = FindNearestEnemyInRange();
        }

        if (focusAction.action.inProgress && targetObject != null)
        {
            Vector3 lookDirection = targetObject.position - transform.position;
            lookDirection.y = 0f;

            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        else if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    Transform FindNearestEnemyInRange()
    {
        // Find all enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            Debug.LogWarning("There are no enemies!");
            return null;
        }

        float closestDistance = Mathf.Infinity;
        Transform closestTransform = null;

        foreach (GameObject enemy in enemies)
        {
            if ((enemy.transform.position - transform.position).magnitude < closestDistance)
            {
                closestDistance = (enemy.transform.position - transform.position).magnitude;
                closestTransform = enemy.transform;
            }
        }

        if (closestDistance > maxEnemyViewDistance)
        {
            // There are no enemies in range
            return null;
        }

        return closestTransform;
    }

    IEnumerator DashRoutine()
    {
        isDashing = true;
        yield return new WaitForSeconds(playerDashLength);
        isDashing = false;
    }
}