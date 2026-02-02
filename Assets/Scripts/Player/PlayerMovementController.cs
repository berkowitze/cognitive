using System;
using System.ComponentModel;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController))]
public class PlayerMovementController : MonoBehaviour
{
    [ReadOnly(true)] public bool isGrounded = true;
    [SerializeField] private LayerMask groundLayerMask;

    [Header("Basic Movement Settings")]
    [SerializeField] private float maxWalkSpeed = 5f;
    [SerializeField] private float walkAcceleration = 40f;
    [SerializeField] private float airControlRatio = 0.75f;
    private float timeWalking = 0f;
    private float timeSinceGrounded = 0f;
    private float yWhenLeftGround;

    [Header("Jump Settings")]
    [SerializeField] private float jumpVelocity = 6f;
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    [SerializeField] private bool hasDoubleJumpAbility = true;
    private bool jumpBuffered = false;
    private float jumpBufferResetTimer = 0f;
    private bool isDoubleJumpUsed = false;
    private bool isStartingJump = false;

    public event Action OnJumped;
    public event Action OnDoubleJumped;
    public event Action<float> OnLanded;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashAcceleration = 70f;
    [SerializeField] private float dashDuration = 0.3f;
    // Time after dashDuration until the dash can be used again
    [SerializeField] private float dashCooldown = .2f;
    private bool isDashing = false;
    private Vector2 dashDirection;
    private bool isStartingDash = false;
    // Time until the dash ends
    private float dashEndTimer = 0f;
    // Time until the dash resets
    private float dashResetTimer = 0f;

    [Header("Crouch Settings")]
    [SerializeField] float crouchWalkSpeedMultiplier = 0.8f;
    [SerializeField] float crouchColliderShrinkRatio = 0.5f;
    [SerializeField] float crouchCameraMoveDistance = 0.5f;
    [SerializeField] float crouchHeightAcceleration = 6f;
    [SerializeField] bool logUncrouchBlockers = false;
    private bool isCrouched = false;
    private bool tryingToUncrouch = false;
    private float originalCharacterControllerHeight;
    private float originalCameraHeight;

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float maxLookAngle;
    [SerializeField] private float fovDashing;
    [SerializeField] private float fovWalking;
    [SerializeField] private float fovAcceleration;
    // assign in inspector since there are multiple cameras in the scene
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera overlayCamera;

    [SerializeField] private LookingAtRaycast lookingAtRaycast;
    // private to force users to use the public RequestForceMove method, which will
    // make sure the player moves to a grounded position
    [SerializeField] private ForceMove forceMove = null!;
#if UNITY_EDITOR
    [SerializeField] private GameObject[] debugForceMoveLocations;
    private int nextForceMoveLocationIndex = 0;
#endif
    public ForceMove cameraForceMove = null!;

    // [Header("Item Rotation Settings")]
    private bool isRotatingItem = false;
    private float targetItemRotation = 0f;

    private CharacterController characterController;
    private PlayerInputController playerInputController;

    private Vector3 velocity;
    private float cameraPitch;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerInputController = GetComponent<PlayerInputController>();
    }

    private void Start()
    {
        originalCharacterControllerHeight = characterController.height;
        originalCameraHeight = playerCamera.transform.localPosition.y;
        SnapToGround();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        UpdateIsGrounded();
    }

    private void OnEnable()
    {
        playerInputController.OnJumpPressed += OnJumpPressed;
        playerInputController.OnDashPressed += OnDashPressed;
        playerInputController.OnCrouchPressed += OnCrouchPressed;
        playerInputController.OnCrouchUnpressed += OnCrouchUnpressed;
        playerInputController.OnRotatePressed += OnRotatePressed;
        playerInputController.OnRotateUnpressed += OnRotateUnpressed;
    }

    private void OnDisable()
    {
        playerInputController.OnJumpPressed -= OnJumpPressed;
        playerInputController.OnDashPressed -= OnDashPressed;
        playerInputController.OnCrouchPressed -= OnCrouchPressed;
        playerInputController.OnCrouchUnpressed -= OnCrouchUnpressed;
        playerInputController.OnRotatePressed -= OnRotatePressed;
        playerInputController.OnRotateUnpressed -= OnRotateUnpressed;
    }

    private void Update()
    {
        if (jumpBufferResetTimer > 0f)
        {
            jumpBufferResetTimer -= Time.deltaTime;
        }
        if (jumpBufferResetTimer <= 0f)
        {
            jumpBuffered = false;
        }

        if (dashResetTimer > 0f)
        {
            dashResetTimer -= Time.deltaTime;
        }
        if (dashEndTimer > 0f)
        {
            dashEndTimer -= Time.deltaTime;
        }
        if (dashEndTimer <= 0f)
        {
            isDashing = false;
        }

        HandleMovement();
        if (isRotatingItem)
        {
            HandleItemRotation();
        }
        else
        {
            HandleCameraRotation();
        }
        HandleCameraFov();
        if (!playerInputController.ignoreMovementInputs)
        {
            HandleCameraHeight();
        }
    }

    private void UpdateIsGrounded()
    {
        isGrounded = velocity.y <= 0 && Physics.SphereCast(
            // origin: groundedRaycastOrigin.transform.position,
            origin: GetGroundedSpherecastOrigin(),
            direction: Vector3.down,
            radius: characterController.radius - .01f,
            maxDistance: 0.2f,
            hitInfo: out _,
            layerMask: LayerMask.GetMask("Environment", "Default"),
            // layerMask: LayerMask.GetMask("Environment"),
            queryTriggerInteraction: QueryTriggerInteraction.Ignore
        );
    }

    private void HandleMovement()
    {
        // stop walking when ignoring movement inputs (yes this is janky)
        if (playerInputController.ignoreMovementInputs) { timeWalking = -1f; }
        if (forceMove.isForceMoving || playerInputController.ignoreMovementInputs) return;
        if (tryingToUncrouch)
        {
            AttemptUncrouch();
        }
        Vector2 input = playerInputController.MovementInput;
        if (input.sqrMagnitude > 0.01f && isGrounded && !isDashing)
        {
            // Since timeWalking = -1 when not walking, when starting to walk we need to immediately set
            // timeWalking = deltaTime, not -1 + deltaTime. Therefore use Max.
            timeWalking = Mathf.Max(Time.deltaTime, timeWalking + Time.deltaTime);
        }
        else
        {
            timeWalking = -1f;
        }
        Vector3 inputDirection = (transform.right * input.x + transform.forward * input.y).normalized * (isGrounded ? 1 : airControlRatio);
        // Vector3 velocityDirection = new Vector3(velocity.x, 0, velocity.z).normalized;
        Vector3 moveDirection =
          isDashing ? new Vector3(dashDirection.x, 0, dashDirection.y)
          : inputDirection.sqrMagnitude > 0.01f ? inputDirection
          : Vector3.zero;

        float targetVelocityMagnitude =
          isDashing ? dashSpeed
          : isGrounded ? maxWalkSpeed * (isCrouched ? crouchWalkSpeedMultiplier : 1f)
          : Mathf.Max(velocity.magnitude, maxWalkSpeed);

        Vector3 targetHorizontalVelocity = moveDirection * targetVelocityMagnitude;
        float targetAcceleration = isDashing ? dashAcceleration : walkAcceleration;
        Vector3 horizontalVelocity = Vector3.MoveTowards(velocity, targetHorizontalVelocity, targetAcceleration * Time.deltaTime);

        float verticalVelocity = isDashing ? 0 : velocity.y;
        if (isGrounded)
        {
            timeSinceGrounded = 0f;
            verticalVelocity = -2f; // small negative to keep grounded
        }
        else
        {
            timeSinceGrounded += Time.deltaTime;
            verticalVelocity += Physics.gravity.y * Time.deltaTime * (verticalVelocity < 0.3f ? 2f : 1f);
        }

        if (isStartingJump)
        {
            verticalVelocity = Mathf.Max(verticalVelocity + jumpVelocity, jumpVelocity);
            isStartingJump = false;
        }

        if (isStartingDash)
        {
            isDashing = true;
            isStartingDash = false;
            dashResetTimer = dashCooldown;
        }

        // Final velocity
        velocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
        bool wasGrounded = isGrounded;
        CollisionFlags collisionFlags = characterController.Move(velocity * Time.deltaTime);
        if (collisionFlags.HasFlag(CollisionFlags.Above))
        {
            // Reset vertical velocity when hitting a ceiling, otherwise the character will stay stuck
            // to the ceiling until gravity makes their positive y velocity negative.
            velocity.y = Mathf.Min(velocity.y, 0.0f);
        }
        UpdateIsGrounded();
        if (wasGrounded && !isGrounded)
        {
            LeftGround();
        }
        else if (!wasGrounded && isGrounded)
        {
            Landed();
        }
    }

    private void LeftGround()
    {
        timeSinceGrounded = 0f;
        yWhenLeftGround = transform.position.y;
    }

    private void Landed()
    {
        isDoubleJumpUsed = false;
        if (jumpBuffered)
        {
            Jumped();
            isStartingJump = true;
        }
        if (!playerInputController.ignoreMovementInputs)
        {
            OnLanded?.Invoke(Mathf.Abs(velocity.y));
        }
    }


    private void Jumped()
    {
        OnJumped?.Invoke();
    }

    private void DoubleJumped()
    {
        OnDoubleJumped?.Invoke();
    }

    /// <summary>
    /// Get duration of time walking
    /// </summary>
    /// <returns>Negative number if not walking, time since started walking if walking</returns>
    public float GetTimeWalking()
    {
        return timeWalking;
    }

    public bool GetIsCrouched()
    {
        return isCrouched;
    }

    private void HandleCameraRotation()
    {
        if (playerInputController.ignoreMovementInputs || cameraForceMove.isForceMoving) return;
        // TODO: Split into x/y sensitivity if needed
        // multiply by 0.01f to tone down sensitivity while keeping mouseSensitivty a sane-ranged float
        Vector2 input = 0.007f * mouseSensitivity * playerInputController.MouseLookInput;

        // Rotate player body left/right
        transform.Rotate(Vector3.up * input.x);

        // Track pitch manually to avoid Euler angle wrap-around issues
        cameraPitch -= input.y;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

        // Apply pitch rotation to camera (rotate about x-axis)
        playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
    }

    private void HandleItemRotation()
    {
        if (GameManager.Instance.GetPickedUpItem() == null) return;

        Pickup pickup = GameManager.Instance.GetPickedUpItem();
        targetItemRotation += playerInputController.MouseLookInput.x;
        pickup.SetTargetRotation(targetItemRotation);

    }

    private void HandleCameraFov()
    {
        float targetFov = isDashing ? fovDashing : fovWalking;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov, Time.deltaTime * fovAcceleration);
    }

    private void HandleCameraHeight()
    {
        float targetHeight = isCrouched ? -crouchCameraMoveDistance : originalCameraHeight;
        playerCamera.transform.localPosition = Vector3.MoveTowards(
            playerCamera.transform.localPosition,
            new Vector3(0, targetHeight, 0),
            Time.deltaTime * crouchHeightAcceleration
        );
    }

    private void OnJumpPressed()
    {
        // Use coyote jump before double jump when available
        if (isGrounded || CanCoyoteJump())
        {
            Jumped();
            isStartingJump = true;
            timeWalking = -1f;
        }
        else if (hasDoubleJumpAbility && !isDoubleJumpUsed)
        {
            DoubleJumped();
            isStartingJump = true;
            isDoubleJumpUsed = true;
        }
        else
        {
            jumpBuffered = true;
            jumpBufferResetTimer = jumpBufferTime;
        }
    }

    private void OnDashPressed()
    {
        if (isDashing || dashResetTimer > 0f || !HasDashPack()) return;
        timeWalking = -1f;
        dashDirection = new Vector2(transform.forward.x, transform.forward.z).normalized;
        isStartingDash = true;
        dashEndTimer = dashDuration;
        dashResetTimer = dashDuration + dashCooldown;
    }

    void OnCrouchPressed()
    {
        isCrouched = true;
        tryingToUncrouch = false;
        characterController.height = originalCharacterControllerHeight * crouchColliderShrinkRatio;
        characterController.center = new Vector3(0, -originalCharacterControllerHeight * crouchColliderShrinkRatio / 2, 0);
    }

    void OnCrouchUnpressed()
    {
        tryingToUncrouch = true;
    }

    void OnRotatePressed()
    {
        if (GameManager.Instance.GetPickedUpItem() == null) return;
        isRotatingItem = true;
    }

    void OnRotateUnpressed()
    {
        isRotatingItem = false;
    }

    private void AttemptUncrouch()
    {
        Vector3 headCenter = transform.position + new Vector3(
            0,
            originalCharacterControllerHeight * 0.5f - characterController.radius,
            0
        );
        bool blocked = Physics.CheckSphere(
            headCenter,
            characterController.radius,
            LayerMask.GetMask("Environment")
        );

        if (blocked && logUncrouchBlockers)
        {
            Collider[] results = new Collider[3];
            Physics.OverlapSphereNonAlloc(
                headCenter,
                characterController.radius,
                 results,
                LayerMask.GetMask("Environment")
            );
            foreach (Collider result in results)
            {
                Debug.Log($"Uncrouch blocked by: {result.gameObject.name}");
            }
        }

        if (!blocked)
        {
            isCrouched = false;
            characterController.height = originalCharacterControllerHeight;
            characterController.center = new Vector3(0, 0, 0);
            tryingToUncrouch = false;
        }
    }

    public Vector3 GetHeadPosition()
    {
        return transform.position + new Vector3(
            0,
            characterController.height * 0.5f - characterController.radius,
            0
        );
    }

    private bool CanCoyoteJump()
    {
        return timeSinceGrounded < coyoteTime && velocity.y < 0 && transform.position.y < yWhenLeftGround;
    }

    public Camera GetCamera()
    {
        return playerCamera;
    }

    public Camera GetOverlayCamera()
    {
        return overlayCamera;
    }

    public Vector3 GetVelocity()
    {
        return velocity;
    }

    public LookingAtRaycast GetLookingAtRaycast()
    {
        return lookingAtRaycast;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Don't push objects without rigidbody or kinematic objects
        if (body == null || body.isKinematic)
            return;

        // Calculate push direction - away from the player
        Vector3 pushDir = new(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Apply force based on player's velocity
        // Use higher force multiplier when dashing
        float forceMagnitude = isDashing ? dashSpeed * 2f : velocity.magnitude;
        body.linearVelocity = pushDir * forceMagnitude;
    }

    public void RequestLockMovement()
    {
        playerInputController.IgnoreMovementInputs();
    }

    private void ResetCameraPitch()
    {
        cameraPitch = playerCamera.transform.localRotation.eulerAngles.x;
    }

    public void RequestUnlockMovement()
    {
        playerInputController.AllowMovementInputs();
        ResetCameraPitch();
    }

    private bool HasDashPack()
    {
        return GameManager.Instance.GetPlayerInventoryController().HasItem(InventoryItem.DASH_PACK);
    }

    private void SnapToGround()
    {
        bool hits = Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 2f, LayerMask.GetMask("Environment"));
        if (!hits) return;
        transform.position = hit.point + 0.5f * characterController.height * Vector3.up + 0.05f * Vector3.up;

    }

    public void RequestForceMove(Vector3 maybeUngroundedTargetPosition, Quaternion rotation, Action onMovedToTarget, float duration = 0.5f)
    {
        velocity = Vector3.zero;
        // cast ray downward to find nearest floor position
        if (Physics.Raycast(maybeUngroundedTargetPosition, Vector3.down, out RaycastHit hit, 3f, LayerMask.GetMask("Environment")))
        {
            // player "center" is at its center, not its feet (oops). and there's an additional offset because of the weird
            // sphere casting happening right now... really should get rid of that or align it with the controller like wtf eli
            Vector3 floorPosition = hit.point + 0.5f * characterController.height * Vector3.up + 0.05f * Vector3.up;
            forceMove.RequestForceMove(floorPosition, rotation, onMovedToTarget, duration);
        }
        else
        {
            Debug.LogError("No floor found for force move; using ungrounded position");
            forceMove.RequestForceMove(maybeUngroundedTargetPosition, rotation, onMovedToTarget, duration);
        }
    }

    private Vector3 GetGroundedSpherecastOrigin()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }
        return characterController.center + transform.position + (0.5f * characterController.height - characterController.radius - .01f) * Vector3.down;
    }

    private void OnDrawGizmos()
    {
        characterController = GetComponent<CharacterController>();

        // SphereCast parameters from UpdateIsGrounded
        Vector3 sphereOrigin = GetGroundedSpherecastOrigin();
        float sphereRadius = characterController.radius - .01f;
        float maxDistance = 0.2f;

        // Draw the sphere at the cast origin
        UpdateIsGrounded();
        Gizmos.color = isGrounded ? Color.gold : Color.black;
        Gizmos.DrawWireSphere(sphereOrigin, sphereRadius);

        // Draw arrow pointing downward for maxDistance
        Vector3 arrowStart = sphereOrigin;
        Vector3 arrowEnd = sphereOrigin + Vector3.down * maxDistance;
        Gizmos.DrawLine(arrowStart, arrowEnd);

        // Draw arrowhead
        float arrowHeadSize = 0.1f;
        Vector3 arrowHeadRight = arrowEnd + new Vector3(arrowHeadSize, arrowHeadSize, 0);
        Vector3 arrowHeadLeft = arrowEnd + new Vector3(-arrowHeadSize, arrowHeadSize, 0);
        Vector3 arrowHeadForward = arrowEnd + new Vector3(0, arrowHeadSize, arrowHeadSize);
        Vector3 arrowHeadBack = arrowEnd + new Vector3(0, arrowHeadSize, -arrowHeadSize);

        Gizmos.DrawLine(arrowEnd, arrowHeadRight);
        Gizmos.DrawLine(arrowEnd, arrowHeadLeft);
        Gizmos.DrawLine(arrowEnd, arrowHeadForward);
        Gizmos.DrawLine(arrowEnd, arrowHeadBack);
    }

#if UNITY_EDITOR
    public void NextForceMoveLocation()
    {
        if (debugForceMoveLocations.Length == 0) return;
        RequestForceMove(debugForceMoveLocations[nextForceMoveLocationIndex].transform.position, debugForceMoveLocations[nextForceMoveLocationIndex].transform.rotation, null);
        nextForceMoveLocationIndex = (nextForceMoveLocationIndex + 1) % debugForceMoveLocations.Length;
    }
#endif
}
