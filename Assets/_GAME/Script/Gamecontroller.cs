using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamecontroller : MonoBehaviour
{
    public int coin = 0;

    void Start()
    {
      QualitySettings.vSyncCount = 1;
      Application.targetFrameRate = 120;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddCoin(int coin)
    { 
        this.coin += coin;
    }
       public void Resetscene()
    {
        SceneManager.LoadScene(0);
    }
}
