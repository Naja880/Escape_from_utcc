using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Switch : MonoBehaviour
{
    public UnityEvent OnEnter;
    public UnityEvent OnExit;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("trigger");
        if (other.CompareTag("Player"))
        {
           OnEnter?.Invoke();
        }

    }
    private void OnTriggerExit(Collider other)
    {
        //Debug.Log("trigger");
        if (other.CompareTag("Player"))
        {
            OnExit?.Invoke();
            gameObject.GetComponent<AudioSource>().Play(0);
        }

    }
}
