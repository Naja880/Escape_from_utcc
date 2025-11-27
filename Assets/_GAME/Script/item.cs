using UnityEngine;

public class item : MonoBehaviour
{
    Gamecontroller gameController;
    public GameObject particle;
   
    private void Awake()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<Gamecontroller>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameController.AddCoin(0);
            gameObject.GetComponent<AudioSource>().Play();
            Instantiate(particle, transform);
            //Debug.Log("Hello Na");
            //gameObject.SetActive(false);
            Destroy(gameObject, 0.5f);
        }

    }
}
