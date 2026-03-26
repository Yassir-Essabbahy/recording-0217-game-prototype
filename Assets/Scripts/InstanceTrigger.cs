using UnityEngine;

public class InstanceTrigger : MonoBehaviour
{
    public Door door;

    // مثال على فتح الباب بعد حدث معين
    public void OpenDoorAfterEvent()
    {
        if (door != null)
        {
            door.TriggerDoorBackward(); // فتح الباب بعد فتح الصورة
        }
    }

    // مثال على فتح الباب عند لمس اللاعب
    public void OpenDoorForward()
    {
        if (door != null)
        {
            door.TriggerDoorForward(); // فتح الباب للأمام
        }
    }
}
