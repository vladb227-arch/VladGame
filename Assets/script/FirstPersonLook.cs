using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public Transform cameraPivot;
    public float mouseSensitivity = 150f;
    private float xRotation = 0f;
    private Vector2 lookInput;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetLookInput(Vector2 input) => lookInput = input;

    void Update()
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime * 0.1f;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime * 0.1f;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}