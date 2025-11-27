using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI text;
    public string prefix = "Score: ";
    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;
    private bool subscribed;

    void OnEnable()
    {
        if (!text) text = GetComponent<TextMeshProUGUI>();
        StartCoroutine(BindWhenReady());
    }

    void OnDisable()
    {
        if (subscribed && GameManager.I != null)
            GameManager.I.OnScoreChanged -= UpdateUI;
        subscribed = false;
    }

    IEnumerator BindWhenReady()
    {
        while (GameManager.I == null) yield return null;

        GameManager.I.OnScoreChanged += UpdateUI;
        subscribed = true;
        UpdateUI(GameManager.I.Score);
    }

    void UpdateUI(int score)
    {
        if (text) text.text = prefix + score;
    }


    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
        Debug.Log("Score reset 0");
    }

    public void ResetScoreAndReload()
    {
        ResetScore(); // รีเซ็ตคะแนนเป็นศูนย์
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // โหลดฉากใหม่
    }
}
