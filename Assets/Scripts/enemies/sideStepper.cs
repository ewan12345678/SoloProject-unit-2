using UnityEngine;

public class sideStepper : MonoBehaviour
{
    public Rigidbody rb;
    public float speedX = 2.5f;
    public float speedZ = 5.0f;
    public int margin = 0;
    

    int dir = 1;




    void Update()
    {
        rb.linearVelocity = new Vector3(speedX, 0, dir * speedZ);

        if(transform.position.z < -margin)
        {
            dir = 1;
        }
        else if(transform.position.z > margin)
        {
            dir = -1;
        }

    }
}
