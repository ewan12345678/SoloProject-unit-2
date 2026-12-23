using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;
    void Update()
    {
        rb.linearVelocity = new Vector3(speed, 0, 0);
    }
}
