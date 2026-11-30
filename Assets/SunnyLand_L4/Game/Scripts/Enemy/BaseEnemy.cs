using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public Transform SpawnPoint;
    public bool isGrounded;
    public bool isJumping;
    public Transform groundCheck;
    public LayerMask groundLayer;  
    public Transform wallCheck;
    public LayerMask wallLayer;  // Enemy gonna turn when coming into contact with both wall and 

    [Header("Enemy Stats")]
    private Rigidbody2D rb2d;
    private Animator Anim;
    private SpriteRenderer sr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
