using System;
using UnityEngine;

public class A2Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;

    public int Current { get; private set; }
    public int Max => maxHealth;

    public event Action<int, int> OnHealthChanged; // Sends (current, max) so the bar can update
    public event Action OnDied; // activates once when health hits 0

    void Awake() => Current = maxHealth;

public void TakeDamage(int amount)
{
    if (Current <= 0) 
    {
        return; // Already dead
    }

    Current = Mathf.Max(Current - amount, 0);
    OnHealthChanged?.Invoke(Current, maxHealth);
    if (SoundManagerS.Instance != null) SoundManagerS.Instance.PlayDamage(); // Plays the damage sound on every hit

    if (Current == 0) 
    {
        OnDied?.Invoke();
    }
}

    public void Heal(int amount)
    {
        Current = Mathf.Min(Current + amount, maxHealth);
        OnHealthChanged?.Invoke(Current, maxHealth);
    }
}