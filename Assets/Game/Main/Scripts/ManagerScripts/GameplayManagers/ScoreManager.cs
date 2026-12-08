using TMPro;
using UnityEngine;


public class ScoreManager : MonoBehaviour
{
    public static int Score;
    public static int Coins;
    public static int EnemiesDefeated;
    public static bool KeepScore; // Set by LevelGoal so the total carries into the next level

    [SerializeField] TMP_Text scoreText; 

    void Awake()
    {
        if (!KeepScore) // Fresh run starts at 0
        {
            Score = 0;
            Coins = 0;
            EnemiesDefeated = 0;
        }
        KeepScore = false; 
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