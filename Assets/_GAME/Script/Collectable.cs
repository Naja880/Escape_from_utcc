using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Collectable : MonoBehaviour
{
    Gamecontroller gamecontroller;
    public GameObject particle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
       gamecontroller = GameObject.FindGameObjectWithTag("GameController").GetComponent<Gamecontroller>(); 
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gamecontroller.AddCoin(1);
            gameObject.GetComponent<AudioSource>().Play();
            Instantiate(particle, transform);
            //Debug.Log("Hello Na");
            //gameObject.SetActive(false);
            Destroy(gameObject,0.5f);
        }

    }
}
