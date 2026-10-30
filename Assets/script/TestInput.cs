using UnityEngine;
using UnityEngine.InputSystem;

public class TestInput : MonoBehaviour
{
    private PlayerInput pInput;

    void Start()
    {
        pInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (pInput == null) return;

        // Проверка прыжка
        if (pInput.actions["Jump"].WasPressedThisFrame())
        {
            Debug.Log("<color=green>ПРЫЖОК НАЖАТ!</color>");
        }

        // Проверка бега
        if (pInput.actions["Sprint"].IsPressed())
        {
            Debug.Log("<color=yellow>БЕГ ЗАЖАТ!</color>");
        }

        // Проверка стрельбы
        if (pInput.actions["Attack"].IsPressed())
        {
            Debug.Log("<color=red>СТРЕЛЬБА ЗАЖАТА!</color>");
        }
    }
}