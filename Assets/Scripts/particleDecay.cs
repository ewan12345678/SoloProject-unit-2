using UnityEngine;

public class particleDecay : MonoBehaviour
{
    public float decayTime = 0.0f;
    void Update()
    {
        decayTime -= Time.deltaTime;
        if(decayTime < 0.0f)
        {
            Destroy(gameObject);
        }
        
    }
}
