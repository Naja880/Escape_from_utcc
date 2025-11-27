using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject spawnObject;
    
    public void Spawn()
    {
        Instantiate(spawnObject, transform.position,transform.rotation);
    }
}
