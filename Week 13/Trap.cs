using UnityEngine;

public class Trap : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public SpawnEnemy spawnEnemy;
    public GameObject healthPack;
    public float spawnRangeX;
    public float spawnRangeY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            float randomX = Random.Range(0, spawnRangeX);
            float randomY = Random.Range(-spawnRangeY, spawnRangeY);

            playerHealth.health -= 10;
            Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);
            spawnEnemy.isSpawning = false;
            Instantiate(healthPack, spawnPosition, Quaternion.identity);
        }
    }
}
