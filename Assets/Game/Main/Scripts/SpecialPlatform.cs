using System.Collections;
using UnityEngine;

public class SpecialPlatform : MonoBehaviour
{
    public enum Mode { Float, Shrink, Collapse, Bounce }

    [SerializeField] Mode mode = Mode.Float;

    [Header("Float - moves back and forth between start and start + offset")]
    [SerializeField] Vector2 floatOffset = new Vector2(3f, 0f); // x = horizontal, y = vertical, both = diagonal
    [SerializeField] float floatSpeed = 1f;

    [Header("Shrink - grows and shrinks over time")]
    [Range(0f, 1f)] [SerializeField] float minScale = 0.3f;
    [SerializeField] float shrinkSpeed = 1.5f;

    [Header("Collapse - shakes, falls, then respawns")]
    [SerializeField] float collapseDelay = 0.6f; // Warning shake time before it drops
    [SerializeField] float respawnTime = 3f;

    [Header("Bounce - launches the player upward")]
    [SerializeField] float bounceSpeed = 15f;

    [Header("Sound")]
    [SerializeField] AudioClip triggerSfx; // Plays on bounce / when collapse starts

    Vector3 startPos;
    Vector3 startScale;
    Collider2D col;
    SpriteRenderer sr;
    bool busy; // True while collapsing or squashing, so it can't trigger twice

    void Awake()
    {
        startPos = transform.position;
        startScale = transform.localScale;
        col = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        float wave = (Mathf.Sin(Time.time * (mode == Mode.Float ? floatSpeed : shrinkSpeed)) + 1f) / 2f; // Smooth 0 -> 1 -> 0

        if (mode == Mode.Float)
            transform.position = startPos + (Vector3)(floatOffset * wave);
        else if (mode == Mode.Shrink)
            transform.localScale = startScale * Mathf.Lerp(minScale, 1f, wave);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        bool fromAbove = other.GetContact(0).normal.y < -0.5f; // Player landed on top of platform

        if (mode == Mode.Float && fromAbove)
        {
            other.transform.SetParent(transform); // Player rides along with platform
        }
        else if (mode == Mode.Collapse && fromAbove && !busy)
        {
            StartCoroutine(Collapse());
        }
        else if (mode == Mode.Bounce && fromAbove)
        {
            Rigidbody2D prb = other.rigidbody;
            prb.linearVelocity = new Vector2(prb.linearVelocity.x, bounceSpeed); // Launch upward
            PlaySound();
            if (!busy) 
            {
                StartCoroutine(Squash());
            }
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (mode == Mode.Float && other.gameObject.CompareTag("Player") && other.transform.parent == transform)
        {
            other.transform.SetParent(null); // Stop riding
        }
    }

    IEnumerator Collapse()
    {
        busy = true;
        PlaySound();

        for (float t = 0; t < collapseDelay; t += Time.deltaTime) // Shake as a warning
        {
            transform.position = startPos + (Vector3)(Random.insideUnitCircle * 0.05f);
            yield return null;
        }

        col.enabled = false; // Player falls through
        float speed = 0f;
        for (float t = 0; t < 1f; t += Time.deltaTime) // Fall with fake gravity
        {
            speed += 20f * Time.deltaTime;
            transform.position += Vector3.down * speed * Time.deltaTime;
            yield return null;
        }

        if (sr != null) 
        {
            sr.enabled = false;
        }
        yield return new WaitForSeconds(respawnTime);

        transform.position = startPos; // Respawn
        if (sr != null) 
        {
            sr.enabled = true;
        }
        col.enabled = true;
        busy = false;
    }

    IEnumerator Squash() // Quick squash so the bounce is visible
    {
        busy = true;
        transform.localScale = new Vector3(startScale.x * 1.2f, startScale.y * 0.6f, startScale.z);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = startScale;
        busy = false;
    }

    void PlaySound()
    {
        if (triggerSfx != null && SoundManager.Instance != null) 
        {
            SoundManager.Instance.PlaySfx(triggerSfx);
        }
    }

    void OnDrawGizmosSelected() // Shows the float path in the Scene view
    {
        if (mode != Mode.Float) return;
        Vector3 from = Application.isPlaying ? startPos : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(from, from + (Vector3)floatOffset);
    }
}