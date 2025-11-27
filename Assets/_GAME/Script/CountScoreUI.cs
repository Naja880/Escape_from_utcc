using TMPro;
using UnityEngine;

public class CountScoreUI : MonoBehaviour
{
    TMP_Text textBox;
    Gamecontroller gameController;
    void Start()
    {
        textBox = GetComponent<TMP_Text>(); 
       gameController =GameObject.FindGameObjectWithTag("GameController").GetComponent<Gamecontroller>();
    }

    // Update is called once per frame
    void Update()
    {
        textBox.text = "Score:" + gameController.coin;
    }
}
