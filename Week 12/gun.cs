using UnityEngine;
using UnityEngine.InputSystem;

public class gun : MonoBehaviour
{
    public GameObject player;
    public GameObject firePoint;
    public GameObject bullet;
    // Update is called once per frame
    void Update()
    {
         if (Keyboard.current.aKey.isPressed)
        {
            firePoint.transform.position = new Vector3(player.transform.position.x-1,player.transform.position.y,player.transform.position.z);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            firePoint.transform.position = new Vector3(player.transform.position.x+1,player.transform.position.y,player.transform.position.z);
        }
        else if (Keyboard.current.wKey.isPressed)
        {
            firePoint.transform.position = new Vector3(player.transform.position.x,player.transform.position.y+1.5F,player.transform.position.z);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            firePoint.transform.position = new Vector3(player.transform.position.x,player.transform.position.y-1.5F,player.transform.position.z);
        }
        if (Keyboard.current.gKey.wasPressedThisFrame)
        { 
            Shoot();
        }
    }
    void Shoot()
    {
        Instantiate(bullet, firePoint.transform.position,firePoint.transform.rotation);
    }
}
