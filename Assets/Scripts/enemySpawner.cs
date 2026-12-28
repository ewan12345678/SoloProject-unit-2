using NUnit.Framework;
using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    public GameObject[] enemies;
    public float margin = 10;
    public float spawnTime;

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = spawnTime;
    }

    void Update()
    {
        if(spawnTimer <= 0.0)
        {
            spawnTimer = spawnTime;
            int randomIndex = Random.Range(0, enemies.Length);
            if(randomIndex == 0)
            {
                Instantiate(enemies[randomIndex], transform.position, transform.rotation);
            }
            else
            {
                Instantiate(enemies[randomIndex], transform.position, new Quaternion(0.0f,0.0f,0.0f,0.0f));
            }
            transform.position = new Vector3(transform.position.x, transform.position.y, Random.Range(-margin, margin));
        }
        else
        {
            spawnTimer -= Time.deltaTime;
        }
    }
}
