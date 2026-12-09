using UnityEngine;
using UnityEngine.UI;

public class ButtonSounds : MonoBehaviour
{
    [SerializeField] AudioClip clickSfx;
    [Range(0f, 1f)] [SerializeField] float volume = 0.8f;

    void Start()
    {
        foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            b.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        if (clickSfx == null) return;

        // Plays on its own object that survives the scene change, so the click isn't cut off
        GameObject go = new GameObject("ClickSound");
        DontDestroyOnLoad(go);
        AudioSource src = go.AddComponent<AudioSource>();
        src.PlayOneShot(clickSfx, volume);
        Destroy(go, clickSfx.length + 0.1f); // Cleans itself up after the sound finishes
    }
}