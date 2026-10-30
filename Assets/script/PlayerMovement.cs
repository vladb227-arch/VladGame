using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Гравитация и прыжок")]
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float jumpCooldown = 0.5f;

    [Header("Проверка земли")]
    public LayerMask groundMask = ~0;
    public float groundCheckDistance = 0.2f;

    [Header("Ссылка на камеру")]
    public Transform cameraTransform;

    private PlayerStats stats;
    private CharacterController controller;
    private Vector3 velocity;
    private float jumpCooldownTimer;
    private Vector2 moveInput;
    private bool isGrounded;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        controller = GetComponent<CharacterController>();
    }

    public void SetMoveInput(Vector2 input) => moveInput = input;
    public void OnJumpInput() => jumpInputReceived = true;
    private bool jumpInputReceived = false;

    void Update()
    {
        if (jumpCooldownTimer > 0f) jumpCooldownTimer -= Time.deltaTime;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = right * moveInput.x + forward * moveInput.y;
        float currentSpeed = stats.isRunning ? stats.runSpeed : stats.walkSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        Vector3 rayOrigin = transform.position - Vector3.up * (controller.height * 0.5f - controller.radius);
        isGrounded = Physics.Raycast(rayOrigin, Vector3.down, controller.radius + groundCheckDistance, groundMask);

        if (isGrounded && velocity.y < 0) velocity.y = -2f;

        if (jumpInputReceived && isGrounded && jumpCooldownTimer <= 0f)
        {
            if (stats.TrySpendStamina(stats.jumpStaminaCost))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpCooldownTimer = jumpCooldown;
            }
        }
        jumpInputReceived = false;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}