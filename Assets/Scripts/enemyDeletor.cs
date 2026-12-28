using UnityEngine;

public class enemyDeletor : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "enemy")
        {
            Destroy(other.gameObject);
        }
    }
}
