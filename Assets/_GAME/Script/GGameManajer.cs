using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (I == null)
        {
            I = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }
}
