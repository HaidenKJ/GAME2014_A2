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
    [SerializeField] int deathZoneDamage = 20; 

    [Header("Stomp / Enemy Hits")]
    [SerializeField] float stompBounce = 8f;
    [SerializeField] int enemyDamage = 75;                    
    [SerializeField] Vector2 knockback = new Vector2(6f, 5f); 
    [SerializeField] float hurtCooldown = 1f; // I-frames

    private Rigidbody2D rb2d;
    private Animator Anim;
    private SpriteRenderer sr;
    private A2Health A2Health;
    private float nextHurtTime;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();
        A2Health = GetComponent<A2Health>();
    }

    void OnEnable()
    {
        if (A2Health != null) A2Health.OnDied += Respawn; // Listens for A2Health reaching 0
    }

    void OnDisable()
    {
        if (A2Health != null) A2Health.OnDied -= Respawn; 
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
        }
        else
        {
            isGrounded = false;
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
            if (SoundManager.Instance != null) SoundManager.Instance.PlayJump(); // Plays the jump sound
        }

        if (isGrounded && Mathf.Abs(joystick.Horizontal) > JoystickHorizontalSensitivity) 
        {
            if (SoundManager.Instance != null) 
            {
                SoundManager.Instance.PlayFootstep();
            }
        }
    }

    void Respawn()
    {
        PlayerPrefs.SetInt(LevelTracker.LastLevelKey, SceneManager.GetActiveScene().buildIndex); // So Play Again/Next Level know which level the player was on
        SceneManager.LoadScene("GameOver");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("DeathZone")) return;

        if (A2Health != null) A2Health.TakeDamage(deathZoneDamage); // Damage first so nothing below can skip it

        if (SpawnPoint != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            transform.position = SpawnPoint.position;
        }

        if (CameraShake.Instance != null) CameraShake.Instance.Shake();
    }

    private void OnCollisionEnter2D(Collision2D col) => HandleEnemy(col);
    private void OnCollisionStay2D(Collision2D col) => HandleEnemy(col); // Still hurts if the player keeps touching the enemy

    void HandleEnemy(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Enemy")) return;

        if (col.GetContact(0).normal.y > 0.5f) // Player needs to hit enemy from above to stomp it, not from the side or below
        {
            Destroy(col.gameObject);
            ScoreManager.AddKill(50);
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, stompBounce);
            Debug.Log("Enemy boinked!");
        }
        else if (Time.time >= nextHurtTime) // Side hit = hurt, with a cooldown so it doesn't drain health every frame
        {
            nextHurtTime = Time.time + hurtCooldown;
            if (A2Health != null) A2Health.TakeDamage(enemyDamage);

            float dir = transform.position.x < col.transform.position.x ? -1f : 1f; // Push away from the enemy
            rb2d.linearVelocity = new Vector2(dir * knockback.x, knockback.y);
            if (CameraShake.Instance != null) CameraShake.Instance.Shake();
        }
    }
}