using UnityEngine;
using UnityEngine.SceneManagement;

// End-of-level goal: touching it saves which level you were on and goes to GameOver
public class LevelGoal3 : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerScript>() == null) return;
        PlayerPrefs.SetInt(LevelTracker.LastLevelKey, SceneManager.GetActiveScene().buildIndex);
        SceneManager.LoadScene("DGame3");
    }
}