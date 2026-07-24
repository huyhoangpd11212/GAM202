using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public Transform player;
    public float mouseSensitivity = 200f;

    public InputAction lookAction;

    private float xRotation = 0f;

    private void OnEnable()
    {
        lookAction.Enable();
    }

    private void OnDisable()
    {
        lookAction.Disable();
    }

    void Update()
    {
        Vector2 mouse = lookAction.ReadValue<Vector2>();

        float mouseX = mouse.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouse.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // Camera nhìn lên xuống
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Player quay trái phải
        player.Rotate(Vector3.up * mouseX);
    }
}