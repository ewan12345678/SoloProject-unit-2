
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;

    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            rb.linearVelocity = new Vector3(0, 0, -speed);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            rb.linearVelocity = new Vector3(0, 0, speed);
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
