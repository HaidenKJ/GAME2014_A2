using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] int points = 10; 
    [SerializeField] AudioClip pickupSfx;
    [SerializeField] float bobHeight = 0.15f; // Little boberto up and down 

    Vector3 startPos;

    void Start() => startPos = transform.position;

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 3f) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        ScoreManager.AddCoin(points);
        if (pickupSfx != null && SoundManager.Instance != null) 
        {
            SoundManager.Instance.PlaySfx(pickupSfx);
        }
        Destroy(gameObject);
    }
}