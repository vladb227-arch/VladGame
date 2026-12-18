using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPresenter : MonoBehaviour
{
    public PlayerView view; // Перетащите сюда Canvas!
    
    private PlayerModel model;
    private CharacterController controller;
    private Transform cam;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        model = GetComponent<PlayerModel>();
        if (model != null) model.Initialize();

        controller = GetComponent<CharacterController>();
        if (Camera.main != null) cam = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (model == null || controller == null || cam == null) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // 1. Чтение ввода (WASD)
        Vector2 moveInput = Vector2.zero;
        if (keyboard.wKey.isPressed) moveInput.y += 1f;
        if (keyboard.sKey.isPressed) moveInput.y -= 1f;
        if (keyboard.aKey.isPressed) moveInput.x -= 1f;
        if (keyboard.dKey.isPressed) moveInput.x += 1f;

        // 2. Чтение ввода (Shift)
        bool isSprintPressed = keyboard.leftShiftKey.isPressed;
        bool isMoving = moveInput.magnitude > 0.1f;

        // 3. Обновляем Model (Стамина тратится)
        model.UpdateStamina(Time.deltaTime, isSprintPressed, isMoving);

        // 4. Движение
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 move = right * moveInput.x + forward * moveInput.y;
        float speed = model.IsRunning ? model.RunSpeed : model.WalkSpeed;
        
        controller.Move(move * speed * Time.deltaTime);

        // 5. Прыжок (Space)
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            if (model.TrySpendStamina(model.JumpStaminaCost))
            {
                velocity.y = Mathf.Sqrt(1.5f * -2f * -9.81f); 
            }
        }

        velocity.y += -9.81f * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 6. Обновляем View (Полоски UI)
        if (view != null)
        {
            view.UpdateUI(model.CurrentHealth, model.MaxHealth, model.CurrentStamina, model.MaxStamina);
        }
    }

    public void TakeDamage(float amount)
    {
        model.TakeDamage(amount);
        if (model.CurrentHealth <= 0)
        {
            if (view != null) view.ShowDeathScreen();
            if (AudioManager.instance != null) AudioManager.instance.PlayDeathMusic();
        }
    }
}