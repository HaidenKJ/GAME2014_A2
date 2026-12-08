using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal3 : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerScript>() == null) return;
        PlayerPrefs.SetInt(LevelTracker.LastLevelKey, SceneManager.GetActiveScene().buildIndex);
        ScoreManager.KeepScore = true; 
        SceneManager.LoadScene("DGame3");
    }
}