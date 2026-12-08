using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Build Settings indexes")] // Scenes
    [SerializeField] private int playSceneIndex = 2;
    [SerializeField] private int instructionsSceneIndex = 1;

    [Header("Play button animation")] // Play button animation, trigger for animation, and animation clip for length
    [SerializeField] private Animator playAnim;
    [SerializeField] private string playTrigger = "Play";
    [SerializeField] private AnimationClip playClip;

    [Header("How To Play button animation")] // same fields as Play button above, except for How To Play button
    [SerializeField] private Animator htpAnim;
    [SerializeField] private string htpTrigger = "HTP";
    [SerializeField] private AnimationClip htpClip;

    [Header("Level Select")]
    [SerializeField] private GameObject levelSelectPanel; // Panel holding the Level 1/2/3 buttons and a Back button

    private bool isTransitioning = false; // prevents multiple button presses from triggering multiple scene loads

    void Start()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false); // Hidden until the Levels button is pressed
    }

    public void OnPlayPressed()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        StartCoroutine(PlayThenLoad(playAnim, playTrigger, playClip, playSceneIndex));
    }

    public void OnHowToPlayPressed()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        StartCoroutine(PlayThenLoad(htpAnim, htpTrigger, htpClip, instructionsSceneIndex));
    }

    // Level Select: hook "Levels" button -> OnLevelSelectPressed, "Back" -> OnLevelSelectBack,
    // and each level button -> OnLevelPressed with its Build Settings index (2, 3, 4)
    public void OnLevelSelectPressed()
    {
        if (isTransitioning || levelSelectPanel == null) return;
        levelSelectPanel.SetActive(true);
    }

    public void OnLevelSelectBack()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    public void OnLevelPressed(int levelIndex)
    {
        if (isTransitioning) return;
        isTransitioning = true;

        LoadByIndex(levelIndex);
    }

    private IEnumerator PlayThenLoad(Animator anim, string trigger, AnimationClip clip, int sceneIndex)
    {
        if (anim != null)
        {
            anim.SetTrigger(trigger);

            if (clip != null)
            {
                yield return new WaitForSeconds(clip.length); // Clip length is adjusted for the state's speed multiplier
            }
        }

        LoadByIndex(sceneIndex);
    }

    private void LoadByIndex(int index) // Loading scene based off index in build settings
    {
        if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Build index " + index + " is not in Build Settings. Scene count: " + SceneManager.sceneCountInBuildSettings);
            isTransitioning = false;
            return;
        }
        SceneManager.LoadScene(index);
    }
}