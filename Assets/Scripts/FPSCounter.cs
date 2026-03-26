using UnityEngine;

public class FPSCounter : MonoBehaviour
{
     void Update() {
        {
            if (Time.frameCount % 30 == 0)
            {
                Debug.Log("FPS: "+ (1f/ Time.deltaTime));
            }
        }
    }
    
}
