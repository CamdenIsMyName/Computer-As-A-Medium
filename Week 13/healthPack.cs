using UnityEngine;

public class healthPack : MonoBehaviour
{
    //public GameObject playerHealth;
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
            //playerHealth = other;
            //playerHealth = other.GetComponent<PlayerHealth>();

            if(other.GetComponent<PlayerHealth>().health <100){
                other.GetComponent<PlayerHealth>().health += 10;
            }
            Destroy(gameObject);
        }
    }
}
