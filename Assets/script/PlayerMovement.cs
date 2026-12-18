using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private CharacterController controller;
    private PlayerPresenter presenter;
    private Transform cam;
    
    private Vector3 velocity;
    private Vector2 moveInput;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        presenter = GetComponent<PlayerPresenter>();
        
        if (Camera.main != null) cam = Camera.main.transform;
    }

    public void SetMoveInput(Vector2 input) => moveInput = input;
    
    // Прыжок
    public void OnJumpInput()
    {
        if (isGrounded && presenter != null)
        {
            // Просим у Presenter разрешение на прыжок (он тратит стамину)
            if (presenter.SpendStaminaForJump())
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
    }

    void Update()
    {
        if (controller == null || cam == null) return;

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = right * moveInput.x + forward * moveInput.y;
        
        // Берем скорость у Presenter (он знает про бег)
        float currentSpeed = 5f; // Базовая скорость
        if (presenter != null)
        {
            currentSpeed = presenter.IsRunning ? presenter.RunSpeed : presenter.WalkSpeed;
        }

        controller.Move(move * currentSpeed * Time.deltaTime);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}