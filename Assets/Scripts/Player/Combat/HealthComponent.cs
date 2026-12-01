using System;
using UnityEngine;

namespace Player.Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 10;
        [SerializeField] private float invincibleDuration = 0.2f; // Avoid taking multiple hits in a single frame

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        public event Action<int, int> OnHealthChanged;
        public event Action<Vector2> OnDamaged;
        public event Action OnDied;

        private float lastHitTime = -999f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount, Vector2 hitDirection)
        {
            if (IsDead || amount <= 0) return;

            if (Time.time - lastHitTime < invincibleDuration) return;

            lastHitTime = Time.time;

            CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
            OnDamaged?.Invoke(hitDirection);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0) Die();
        }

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