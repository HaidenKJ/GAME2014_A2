using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    // public Transform SpawnPoint; Don't need rn
    public bool isGrounded;
    public bool isJumping;
    public Transform PlatformCheck;
    public LayerMask PlatformLayer;  
    public Transform wallCheck;
    public LayerMask wallLayer;  // Enemy gonna turn when coming into contact with both wall and box
    protected int direction = 1; // 1 = right, -1 = left

    [Header("Enemy Stats")]
    protected Rigidbody2D rb2d;
    protected Animator Anim;
    protected SpriteRenderer sr;
    [SerializeField] public float MoveSpeed = 300f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheck();
        sr.flipX = direction < 0;
        PlatformCheck.localPosition = new Vector3(Mathf.Abs(PlatformCheck.localPosition.x) * direction, PlatformCheck.localPosition.y, 0);
        Move();
    }

    protected virtual void Move()
    {
        rb2d.linearVelocity = new Vector2(direction * 2f, rb2d.linearVelocity.y);
    }

    void GroundCheck()
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position, PlatformCheck.position, PlatformLayer | wallLayer);

        Debug.DrawLine(transform.position, PlatformCheck.position, hit.collider != null ? Color.red : Color.green);
        
        if (hit.collider != null)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    void OnCollisionStay2D(Collision2D Wall)
    {
        foreach (ContactPoint2D current in Wall.contacts)
        {
            if (Mathf.Abs(current.normal.x) > 0.5f)
            {
                direction = current.normal.x > 0 ? 1 : -1;
                break;
            }
        }
    }
}