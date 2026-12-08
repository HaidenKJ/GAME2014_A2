using UnityEngine;

public class ChargerEnemy : BaseEnemy
{
    [Header("Charger")]
    [SerializeField] float visionRange = 8f;
    [SerializeField] float chargeSpeed = 8f;
    [SerializeField] float maxChargeTime = 2f; // Stops charging after this long, then idles or re-charges if it sees the player again
    [SerializeField] int contactDamage = 50;   // Damage dealt to the player

    [Header("Animation")]
    [SerializeField] string animParam = "AnimState";
    [SerializeField] int idleState = 0; // Value that plays the idle animation
    [SerializeField] int runState = 1;  // Value that plays the run animation

    Transform player; 
    bool isCharging;
    bool hasHit; // Stops damage from being dealt twice
    int chargeDir;
    float chargeEnd;

    protected override void Start()
    {
        base.Start();

        // Works with SunnyLand & A2
        PlayerScript a2Player = FindAnyObjectByType<PlayerScript>();
        if (a2Player != null) player = a2Player.transform;
        else
        {
            PlayerSunny labPlayer = FindAnyObjectByType<PlayerSunny>();
            if (labPlayer != null) player = labPlayer.transform;
        }

        if (player == null) Debug.LogWarning(name + ": no player found in the scene, charger will stay idle");
    }

    protected override void Move()
    {
        if (player == null) return;

        if (!isCharging && CanSeePlayer())
        {
            isCharging = true;
            chargeDir = player.position.x > transform.position.x ? 1 : -1; // Steer toward the player
            chargeEnd = Time.time + maxChargeTime;
        }

        if (isCharging && Time.time > chargeEnd) isCharging = false;

        if (isCharging) direction = chargeDir; // Faces the charge direction (BaseEnemy flips the sprite from this)

        float speed = isCharging ? chargeDir * chargeSpeed : 0f; // Idle
        rb2d.linearVelocity = new Vector2(speed, rb2d.linearVelocity.y);

        if (Anim != null) Anim.SetInteger(animParam, isCharging ? runState : idleState);
    }

    bool CanSeePlayer()
    {
        Vector2 toPlayer = player.position - transform.position;

        if (toPlayer.magnitude > visionRange) return false;   // Too far away
        if (Mathf.Abs(toPlayer.y) > 2f) return false;  // if player is on a much higher/lower platform

        // Line of sight: terrain in the way blocks the view (either side, so it can turn around)
        return !Physics2D.Linecast(transform.position, player.position, PlatformLayer | wallLayer);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCharging) return; // Only dies and deals damage while charging

        if (TryHitPlayer(collision)) return;

        bool isWall = (wallLayer.value & (1 << collision.gameObject.layer)) != 0;
        if (isWall && Mathf.Abs(collision.GetContact(0).normal.x) > 0.5f) 
        {
            Destroy(gameObject); // Dies on hitting a wall head on
        }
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
        if (hasHit) return true;

        Collider2D hit = collision.collider;

        bool isPlayer = hit.GetComponentInParent<PlayerScript>() != null || hit.GetComponentInParent<PlayerSunny>() != null;
        if (!isPlayer) return false;

        // Damages whichever health script the player has
        A2Health a2Health = hit.GetComponentInParent<A2Health>();
        Health labHealth = hit.GetComponentInParent<Health>();
        if (a2Health != null) 
        {
            a2Health.TakeDamage(contactDamage);
        }
        else if (labHealth != null) 
        {
            labHealth.TakeDamage(contactDamage);
        }
        else return false; 

        hasHit = true;
        Destroy(gameObject); // Dies hitting the player
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange); 
    }
}