using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static int Score;
    public static int Coins;
    public static int EnemiesDefeated;

    [SerializeField] TMP_Text scoreText; 

    void Awake()
    {
        Score = 0;
        Coins = 0;
        EnemiesDefeated = 0;
    }

    void Update()
    {
        if (scoreText != null) 
        {
            scoreText.text = "Score: " + Score;
        }
    }

    public static void AddCoin(int points)
    {
        Coins++;
        Score += points;
    }

    public static void AddKill(int points)
    {
        EnemiesDefeated++;
        Score += points;
    }
}