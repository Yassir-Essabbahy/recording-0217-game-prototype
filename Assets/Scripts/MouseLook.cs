using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 60f;
    public float controllerSensitivity = 200f; 

    public Transform cameraTransform;
  
    
    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Vector2 lookInput = Vector2.zero;

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            if (mouseDelta.sqrMagnitude > 0.01f)
            {
                lookInput = mouseDelta * mouseSensitivity * Time.deltaTime;
            }
        }

        
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.rightStick.ReadValue();

            if (stick.sqrMagnitude > 0.01f)
            {
                lookInput = stick * controllerSensitivity * Time.deltaTime;
            }
        }

        float mouseX = lookInput.x;
        float mouseY = lookInput.y;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.Rotate(Vector3.up * mouseX);
    }

    void LateUpdate()
    {
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}