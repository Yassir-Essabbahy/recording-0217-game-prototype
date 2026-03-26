using UnityEngine;

public class SimpleMove : MonoBehaviour
{
    public float speed = 3f;
    public float smooth = 8f;

    CharacterController controller;
    Vector3 currentVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 targetMove = new Vector3(x, 0, z).normalized * speed;
        currentVelocity = Vector3.Lerp(currentVelocity, targetMove, smooth * Time.deltaTime);

        controller.Move(currentVelocity * Time.deltaTime);
    }
}
