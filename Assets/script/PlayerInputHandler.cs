using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerMovement movement;
    private PlayerStats stats;
    private FirstPersonLook look;
    private Weapon weapon;

    private Vector2 moveInput;
    private Vector2 lookInput;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        stats = GetComponent<PlayerStats>();
        look = GetComponent<FirstPersonLook>();
        weapon = GetComponentInChildren<Weapon>(); // Ищем оружие на камере
    }

    void OnEnable()
    {
        var input = GetComponent<PlayerInput>();
        if (input == null) return;

        // Подписываемся на события из MyControls
        input.actions["Move"].performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.actions["Move"].canceled += ctx => moveInput = Vector2.zero;

        input.actions["Look"].performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        input.actions["Look"].canceled += ctx => lookInput = Vector2.zero;

        input.actions["Jump"].performed += ctx => movement.OnJumpInput();
        
        input.actions["Attack"].started += ctx => { if (weapon != null) weapon.SetShooting(true); };
        input.actions["Attack"].canceled += ctx => { if (weapon != null) weapon.SetShooting(false); };

        input.actions["Sprint"].started += ctx => stats.SetSprint(true);
        input.actions["Sprint"].canceled += ctx => stats.SetSprint(false);
    }

    void Update()
    {
        // Передаем значения движения и обзора каждый кадр
        if (movement != null) movement.SetMoveInput(moveInput);
        if (look != null) look.SetLookInput(lookInput);
    }
}