using UnityEngine;

public class ChargerEnemy : BaseEnemy
{
    [Header("Charger")]
    [SerializeField] float visionRange = 15f; 
    [SerializeField] float chargeSpeed = 8f; 
    [SerializeField] float maxChargeTime = 2f; // Stops charging after this long, then idles or re-charges if it sees the player again
    [SerializeField] int contactDamage = 50; // Damage dealt to the player 

    [Header("Animation")]
    [SerializeField] string animParam = "AnimState"; 
    [SerializeField] int idleState = 0; // Value that plays the idle animation
    [SerializeField] int runState = 1; // Value that plays the run animation

    PlayerSunny player;
    bool isCharging;
    bool hasHit; // Stops damage from being dealt twice
    int chargeDir;
    float chargeEnd;

    protected override void Start()
    {
        base.Start();
        player = FindAnyObjectByType<PlayerSunny>(); // Finds player by script
    }

    protected override void Move()
    {
        if (player == null) return;

        if (!isCharging && CanSeePlayer())
        {
            isCharging = true;
            chargeDir = player.transform.position.x > transform.position.x ? 1 : -1;
            chargeEnd = Time.time + maxChargeTime;
        }

        if (isCharging && Time.time > chargeEnd) isCharging = false;

        if (isCharging) 
        {
            direction = chargeDir; // Overrides the wall turn from BaseEnemy so it keeps pushing forward
        }

        float speed = isCharging ? chargeDir * chargeSpeed : 0f; // Idle = standing still
        rb2d.linearVelocity = new Vector2(speed, rb2d.linearVelocity.y);

        if (Anim != null) 
        {
            Anim.SetInteger(animParam, isCharging ? runState : idleState); // Switches between idle and run
        }
    }

    bool CanSeePlayer()
    {
        Vector2 toPlayer = player.transform.position - transform.position;

        if (toPlayer.magnitude > visionRange) return false; // Too far away
        if (Mathf.Sign(toPlayer.x) != direction) return false; // Player is behind it
        return !Physics2D.Linecast(transform.position, player.transform.position, PlatformLayer | wallLayer); // Terrain in the way blocks the view
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCharging) return; // Only dies and deals damage while charging

        if (TryHitPlayer(collision)) return;

        bool isWall = (wallLayer.value & (1 << collision.gameObject.layer)) != 0; // Wall or box layer
        if (isWall && Mathf.Abs(collision.GetContact(0).normal.x) > 0.5f) Destroy(gameObject); // Dies on hitting a wall head on, not when touching the floor
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (isCharging) 
        {
            TryHitPlayer(collision); // Catches a player who was already touching when the charge started
        }
    }

    bool TryHitPlayer(Collision2D collision)
    {
        if (hasHit) return true; // Damage was already dealt

        Health health = collision.collider.GetComponentInParent<Health>(); // Looks on the player root, even if a child collider was hit
        if (health == null || collision.collider.GetComponentInParent<PlayerSunny>() == null) return false; // Not the player

        hasHit = true;
        health.TakeDamage(contactDamage);
        Destroy(gameObject); // Dies on hitting the player
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * direction * visionRange); // Shows the vision range when selected
    }
}