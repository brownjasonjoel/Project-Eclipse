using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Transform cameraRoot;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;

    [Header("Crouch")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchHeight = 1f;

    [Header("Slide")]
    [SerializeField] private float slideSpeed = 12f;
    [SerializeField] private float slideDuration = 0.5f;

    private bool isSprinting;
    private bool isCrouching;
    private bool isSliding;
    private float slideTimer;
    private Vector3 slideDirection;

    private Vector3 cameraStandingPosition;

    private PlayerControls controls;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float cameraPitch;
    private float verticalVelocity;

    [Header("Knockback")]
    [SerializeField] private float knockbackDeceleration = 20f;

    private Vector3 knockbackVelocity;

    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    private void Start()
    {
        cameraStandingPosition =
            cameraRoot.localPosition;
    }

    private void Awake()
    {
        controls = new PlayerControls();

        controls.Player.Move.performed +=
            ctx => moveInput = ctx.ReadValue<Vector2>();

        controls.Player.Move.canceled +=
            ctx => moveInput = Vector2.zero;

        controls.Player.Look.performed +=
             ctx => lookInput = ctx.ReadValue<Vector2>();

        controls.Player.Look.canceled +=
            ctx => lookInput = Vector2.zero;

        controls.Player.Jump.performed +=
            ctx => Jump();

        controls.Player.Sprint.performed +=
             ctx => isSprinting = true;

        controls.Player.Sprint.canceled +=
            ctx => isSprinting = false;

        controls.Player.Crouch.performed +=
            ctx => {
                if (isSprinting &&
                    moveInput.y > 0.1f &&
                    !isSliding)
                {
                    StartSlide();
                }
                else if (!isSliding)
                {
                    ToggleCrouch();
                }
            };
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        HandleLook();

        if (isSliding)
        {
            slideTimer -= Time.deltaTime;

            controller.Move(
                slideDirection *
                slideSpeed *
                Time.deltaTime);

            if (slideTimer <= 0f)
            {
                isSliding = false;
            }
        }

        if (!isSliding)
        {
            Vector3 move =
                transform.right * moveInput.x +
                transform.forward * moveInput.y;

            float currentSpeed =
                isSprinting ?
                sprintSpeed :
                walkSpeed;

            controller.Move(
                move *
                currentSpeed *
                Time.deltaTime);
        }

        if (controller.isGrounded &&
            verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity +=
            gravity * Time.deltaTime;

        controller.Move(
            Vector3.up *
            verticalVelocity *
            Time.deltaTime);

        // Apply knockback independently of normal movement
        if (knockbackVelocity.magnitude > 0.1f)
        {
            controller.Move(knockbackVelocity * Time.deltaTime);

            // Gradually reduce knockback
            knockbackVelocity = Vector3.MoveTowards(
                knockbackVelocity,
                Vector3.zero,
                knockbackDeceleration * Time.deltaTime
            );
        }
        else
        {
            knockbackVelocity = Vector3.zero;
        }
    }

    public void ApplyKnockback(Vector3 direction, float force, float upwardForce)
    {
        direction.y = 0f;
        direction.Normalize();

        knockbackVelocity = direction * force;

        // Add a small upward push
        verticalVelocity = Mathf.Max(verticalVelocity, upwardForce);
    }

    private void HandleLook()
    {
        float mouseX = lookInput.x * 0.1f;
        float mouseY = lookInput.y * 0.1f;

        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -85f,
            85f);

        cameraRoot.localRotation =
            Quaternion.Euler(
                cameraPitch,
                0,
                0);

        transform.Rotate(
            Vector3.up * mouseX);
    }

    private void Jump()
    {
        if (!controller.isGrounded)
            return;

        verticalVelocity =
            Mathf.Sqrt(
                jumpHeight *
                -2f *
                gravity);
    }

    private void ToggleCrouch()
    {
        isCrouching = !isCrouching;

        if (isCrouching)
        {
            controller.height = crouchHeight;
            controller.center =
                new Vector3(
                    0,
                    crouchHeight / 2f,
                    0);

            cameraRoot.localPosition =
                new Vector3(
                    cameraStandingPosition.x,
                    cameraStandingPosition.y - 0.5f,
                    cameraStandingPosition.z);
        }
        else
        {
            controller.height = standingHeight;
            controller.center =
                new Vector3(
                    0,
                    standingHeight / 2f,
                    0);

            cameraRoot.localPosition =
                cameraStandingPosition;
        }
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        slideDirection = transform.forward;

        if (!isCrouching)
        {
            ToggleCrouch();
        }
    }
}
