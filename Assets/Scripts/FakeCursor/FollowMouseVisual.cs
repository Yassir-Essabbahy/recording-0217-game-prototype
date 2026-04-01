using UnityEngine;
using UnityEngine.InputSystem.UI;

public class FollowMouseVisual : MonoBehaviour
{
    private VirtualMouseInput vMouse;

    void Start()
    {
        // كنقلبو على السكربت ديال Unity اللي كيتحكم في العقل دالماوس
        vMouse = FindFirstObjectByType<VirtualMouseInput>();
    }

    void LateUpdate()
    {
        // كنقولو للتصويرة: "فين ما مشى الماوس الوهمي، سيري معاه نيشان!"
        if (vMouse != null && vMouse.virtualMouse != null)
        {
            transform.position = vMouse.virtualMouse.position.ReadValue();
        }
    }
}