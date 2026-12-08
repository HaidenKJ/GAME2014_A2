using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; } // Lets any script call " SoundManager.Instance "

    [Header("Music")]
    [SerializeField] AudioClip musicClip; // Background track, loops forever
    [SerializeField] bool playMusicOnStart = true;
    [Range(0f, 1f)] [SerializeField] float musicVolume = 0.4f;

    [Header("Sound Effects")]
    [SerializeField] AudioClip[] footstepSfx; // One or more clips, a random one plays each step
    [SerializeField] AudioClip jumpSfx;
    [SerializeField] AudioClip damageSfx;
    [Range(0f, 1f)] [SerializeField] float sfxVolume = 0.8f;
    [Range(0f, 1f)] [SerializeField] float footstepVolume = 0.5f; // Separate volume since footsteps repeat a lot and can get loud
    [SerializeField] float pitchVariation = 0.08f; // Random pitch wiggle 
    [SerializeField] float footstepInterval = 0.35f; // Seconds between steps while walking
    [SerializeField] float jumpCooldown = 0.3f; // Stops the jump sound from stacking 

    AudioSource musicSource;
    AudioSource sfxSource;
    float lastJumpTime;
    float lastFootstepTime;

    void Awake()
    {
        if (Instance != null && Instance != this) // Only one manager allowed, extras destroy themselves
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Start()
    {
        if (playMusicOnStart) PlayMusic();
    }

    void OnValidate()
    {
        if (musicSource != null) musicSource.volume = musicVolume; // Lets me adjust the music volume live in the Inspector
    }

    public void PlayMusic()
    {
        if (musicClip == null) return;
        musicSource.clip = musicClip;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();

    public void PlayFootstep()
    {
        if (footstepSfx == null || footstepSfx.Length == 0) return;
        if (Time.time < lastFootstepTime + footstepInterval) return; // Safe to call every frame, the interval is handled here
        lastFootstepTime = Time.time;
        PlaySfx(footstepSfx[Random.Range(0, footstepSfx.Length)], footstepVolume);
    }

    public void PlayJump()
    {
        if (Time.time < lastJumpTime + jumpCooldown) return;
        lastJumpTime = Time.time;
        PlaySfx(jumpSfx);
    }

    public void PlayDamage() => PlaySfx(damageSfx);

    public void PlaySfx(AudioClip clip) => PlaySfx(clip, sfxVolume); // Public so other scripts can play any clip later (enemy death, pickups)

    void PlaySfx(AudioClip clip, float volume)
    {
        if (clip == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip, volume);
    }
}

// I can either make another soundmanager per scene, or I can have it change music and sounds depending on scene....