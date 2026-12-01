using Combat;
using UnityEngine;

namespace Traps
{
    // Shared by all traps: finds a target standing on the trap and damages it
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class Trap : MonoBehaviour
    {
        [Header("Damage")]
        [SerializeField] private int damage = 1;
        [SerializeField] private Vector2 hitSize = new Vector2(0.8f, 0.7f);
        [SerializeField] private LayerMask targetLayers;

        [Header("Animation")]
        [SerializeField] protected Sprite[] frames;
        [SerializeField] protected float fps = 10f;

        private SpriteRenderer sr;

        protected virtual void Awake() => sr = GetComponent<SpriteRenderer>();

        protected void ShowFrame(int index) => sr.sprite = frames[Mathf.Clamp(index, 0, frames.Length - 1)];

        // Returns true if something alive was on the trap. The hero's invincibility time limits repeated damage
        protected bool TryHit()
        {
            Collider2D hit = Physics2D.OverlapBox(transform.position, hitSize, 0f, targetLayers);
            if (hit == null) return false;

            IDamageable target = hit.GetComponent<IDamageable>();
            if (target == null || target.IsDead) return false;

            Vector2 direction = hit.bounds.center - transform.position;
            if (direction.sqrMagnitude < 0.01f) direction = Vector2.down;

            target.TakeDamage(damage, direction.normalized);
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position, hitSize);
        }
    }
}
