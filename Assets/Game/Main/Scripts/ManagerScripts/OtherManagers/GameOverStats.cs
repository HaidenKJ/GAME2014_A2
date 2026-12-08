using TMPro;
using UnityEngine;

public class GameOverStats : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] TMP_Text achievementsText;

    void Start()
    {
        if (scoreText != null) 
        {
            scoreText.text = "Final Score: " + ScoreManager.Score;
        }

        if (statsText != null)
        {
            statsText.text = "Coins: " + ScoreManager.Coins + "\nEnemies Stomped: " + ScoreManager.EnemiesDefeated;
        }

        if (achievementsText != null)
        {
            string Gorb = "";
            if (ScoreManager.Coins >= 10) 
            {
                Gorb += "Coin Collector\n";
            }
            if (ScoreManager.EnemiesDefeated >= 3)
            { 
                Gorb += "Slime Stomper\n";
            }
            if (ScoreManager.EnemiesDefeated == 0)
            {
                 Gorb += "Pacifist\n";
            }
            if (ScoreManager.Score >= 300) 
            {
                Gorb += "High Roller\n";
            }

            achievementsText.text = Gorb == "" ? "No achievements yet" : "Achievements:" + Gorb;
        }
    }
}