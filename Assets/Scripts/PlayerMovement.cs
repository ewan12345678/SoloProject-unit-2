
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float drag = 0.02f;
    public Rigidbody rb;
    public GameObject bullet;
    public GameObject bulletPos;

    public float shootDelay = 0.0f;

    private bool canShoot = true;
    private float shootTimer;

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
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, drag);

        }

        if (Keyboard.current.spaceKey.isPressed)
        {
            if (canShoot)
            {
                Instantiate(bullet, bulletPos.transform.position, bulletPos.transform.rotation);
                shootTimer = shootDelay;
                canShoot = false;
            }
        }
        if(!canShoot)
        {
            shootTimer-= Time.deltaTime;
            if(shootTimer <= 0)
            {
                canShoot = true;
            }
        }
    }
}
