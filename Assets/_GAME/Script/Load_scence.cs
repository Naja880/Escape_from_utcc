using UnityEngine;
using UnityEngine.SceneManagement;

public class GotoNextSceneOmtrigger : MonoBehaviour
{
    public string nextSceneName = "NextScene";
    public string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {

            SceneManager.LoadScene(nextSceneName);
        }

    }
}