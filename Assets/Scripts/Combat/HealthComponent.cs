using System;
using UnityEngine;

namespace Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 10;
        [SerializeField] private float invincibleDuration = 0.05f; // Avoid taking multiple hits in a single frame

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        public event Action<int, int> OnHealthChanged;
        public event Action<Vector2> OnDamaged;
        public event Action OnDied;

        private float lastHitTime = -999f;
        private float blockedUntil = -999f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount, Vector2 hitDirection)
        {
            if (IsDead || amount <= 0) return;

            if (Time.time < blockedUntil) return; // Protected by a shield

            if (Time.time - lastHitTime < invincibleDuration) return;

            lastHitTime = Time.time;

            CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
            OnDamaged?.Invoke(hitDirection);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0) Die();
        }

        // Ignores all damage for a short time
        public void BlockDamage(float time) => blockedUntil = Mathf.Max(blockedUntil, Time.time + time);

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;

            CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void Die()
        {
            IsDead = true;
            OnDied?.Invoke();
        }
    }
}