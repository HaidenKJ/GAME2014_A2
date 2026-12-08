using Shapes2D;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    [Header("Setup")]
    public Joystick joystick;
    public Transform SpawnPoint;
    public bool isGrounded;
    public bool isJumping;
    public Transform groundCheck;
    public LayerMask groundLayer;   

    [Header("Joystick Sense - Default = Horizontal(0.2) & Vertical(0.15)")]
    [Range(0f,1f)] public float JoystickHorizontalSensitivity = 0.2f;
    [Range(0f,1f)] public float JoystickVerticalSensitivity = 0.15f;

    [Header("Player Movement - Default = Horizontal(500) & Vertical(10000)")]
    [SerializeField] public float HorizontalForce = 500f;
    [SerializeField] public float VerticalForce = 10000f;

    [Header("Health")]
    [SerializeField] int deathZoneDamage = 20; // HP lost each time the player touches a DeathZone

    private Rigidbody2D rb2d;
    private Animator Anim;
    private SpriteRenderer sr;
    private Health health;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        if (health != null) health.OnDied += Respawn; // Listens for health reaching 0
    }

    void OnDisable()
    {
        if (health != null) health.OnDied -= Respawn; // Stops listening
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position, groundCheck.position, groundLayer);
        Debug.DrawLine(transform.position, groundCheck.position, hit.collider != null ? Color.red : Color.green);

        if (hit.collider != null)
        {
            isGrounded = true;
            isJumping = false;
            // Debug.Log("Player can jump!");
        }
        else
        {
            isGrounded = false;
            // Debug.Log("Player cannot jump");
        }
        
        Move();
    }

    private void Move()
    {
        if (joystick.Horizontal > JoystickHorizontalSensitivity)
        {
            // Moving Right
            rb2d.AddForce(Vector2.right * HorizontalForce * Time.deltaTime);
            sr.flipX = false;
            if(!isJumping)Anim.SetInteger("AnimState", 1);
        }

        else if (joystick.Horizontal < -JoystickHorizontalSensitivity)
        {
            // Moving Left
            rb2d.AddForce(Vector2.left * HorizontalForce * Time.deltaTime);
            sr.flipX = true;
            if(!isJumping)Anim.SetInteger("AnimState", 1);
        }

        else if (!isJumping)
        {
            Anim.SetInteger("AnimState", 0);
   
        }

        if (joystick.Vertical > JoystickVerticalSensitivity && isGrounded)
        {
            // Jump
            rb2d.AddForce(Vector2.up * VerticalForce * Time.deltaTime);
            isJumping = true;
            Anim.SetInteger("AnimState" , 2);
            if (SoundManagerS.Instance != null) SoundManagerS.Instance.PlayJump(); // Plays the jump sound
        }

        if (isGrounded && Mathf.Abs(joystick.Horizontal) > JoystickHorizontalSensitivity) // Only steps while on the ground and actually moving
        {
            if (SoundManagerS.Instance != null) 
            {
                SoundManagerS.Instance.PlayFootstep();
            }
        }
    }

    void Respawn()
    {
        // rb2d.linearVelocity = Vector2.zero;
        // transform.position = SpawnPoint.position;
        // health.Heal(health.Max); // Refills health

        SceneManager.LoadScene("SunnyLand"); // Budget restart functionality :)
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathZone") && SpawnPoint != null)
        {
           rb2d.linearVelocity = Vector2.zero;
           transform.position = SpawnPoint.position;  
           CameraShake.Instance.Shake();
           if (health != null) health.TakeDamage(deathZoneDamage); // Lose HP when touching a DeathZone
           Debug.Log("Player touched DeathZone");
        }
    }
}