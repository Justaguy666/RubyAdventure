using System.Collections;
using UnityEngine;

namespace Combat
{
    [RequireComponent(typeof(Animator), typeof(Rigidbody2D), typeof(HealthComponent))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class HitReaction : MonoBehaviour
    {
        [Header("Knockback")]
        [SerializeField] private float knockbackForce = 3f;
        [SerializeField] private float knockbackDuration = 0.15f;
        [SerializeField] private float stunDuration = 0.42f; // Total stun time, matches the Hurt clip

        [Header("Flash")]
        [SerializeField] private Color flashColor = new Color(1f, 0.4f, 0.4f);
        [SerializeField] private float flashDuration = 0.1f;

        [Header("Death")]
        [SerializeField] private float deathDuration = 1f;
        [SerializeField] private bool destroyOnDeath = true;

        public bool IsStunned { get; private set; }

        private HealthComponent health;
        private Rigidbody2D rb;
        private Animator anim;
        private SpriteRenderer sr;
        private Color originalColor;

        private static readonly int HurtHash = Animator.StringToHash("Hurt");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            sr = GetComponent<SpriteRenderer>();
            originalColor = sr.color;
        }

        private void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
            health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            health.OnDamaged -= HandleDamaged;
            health.OnDied -= HandleDied;

            // Coroutines stop when the object is deactivated, so reset their state here
            IsStunned = false;
            sr.color = originalColor;
        }

        private void HandleDamaged(Vector2 hitDirection)
        {
            if (health.IsDead) return;

            anim.SetTrigger(HurtHash);
            StopAllCoroutines();

            StartCoroutine(Knockback(hitDirection));
            StartCoroutine(Flash());
        }

        private void HandleDied()
        {
            StopAllCoroutines();
            sr.color = originalColor;
            anim.SetBool(IsDeadHash, true);

            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            if (destroyOnDeath)
            {
                Destroy(gameObject, deathDuration);
            }
        }

        private IEnumerator Knockback(Vector2 dir)
        {
            IsStunned = true;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(dir.normalized * knockbackForce, ForceMode2D.Impulse);
            yield return new WaitForSeconds(knockbackDuration);
            rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(Mathf.Max(0f, stunDuration - knockbackDuration));
            IsStunned = false;
        }

        private IEnumerator Flash()
        {
            sr.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            sr.color = originalColor;
        }
    }
}