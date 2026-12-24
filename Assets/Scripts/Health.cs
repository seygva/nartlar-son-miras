using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public UnityEvent onDied = new UnityEvent();
    public int CurrentHealth { get; private set; }
    private void Awake() => CurrentHealth = maxHealth;

    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Max(0, amount));
        if (CurrentHealth == 0) onDied?.Invoke();
    }

    public void Restore(int amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Max(0, amount));
    }
}
