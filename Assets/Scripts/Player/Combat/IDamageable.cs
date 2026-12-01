using UnityEngine;

namespace Player.Combat
{
    public interface IDamageable
    {
        bool IsDead { get; }
        void TakeDamage(int amount, Vector2 hitDirection);
    }
}

