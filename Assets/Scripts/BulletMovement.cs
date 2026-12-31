using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;
    public GameObject explosionFx;

    void Update()
    {
        rb.linearVelocity = new Vector3(speed, 0, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered collision");
        if(other.gameObject.tag == "bulletDestroy")
        {
            Debug.Log("destroyed self");
            Destroy(gameObject);
        }
        if(other.gameObject.tag == "enemy")
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
            Instantiate(explosionFx, other.gameObject.transform.position, other.gameObject.transform.rotation);
            
        }

    }
}
