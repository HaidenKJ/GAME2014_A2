using UnityEngine;

public class HopperEnemy : BaseEnemy
{
    [Header("Hopper")]
    [SerializeField] float hopForce = 3f; // Upward speed of each hop
    [SerializeField] float hopInterval = 0.5f; // Seconds between hops
    float nextHop;

    protected override void Move()
    {
        base.Move(); // Keeps the normal patrol movement

        if (isGrounded && Time.time >= nextHop) // Only jumps when standing on something
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, hopForce);
            nextHop = Time.time + hopInterval;
        }
    }
}

// Wanna add groundcheck and jump animation to this, but first I wanna finish the Lab