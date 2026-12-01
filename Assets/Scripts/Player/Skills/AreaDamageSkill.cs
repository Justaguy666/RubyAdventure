using Combat;
using Core;
using System.Collections;
using UnityEngine;

namespace Player.Skills
{
    // Damages every enemy in a circle, once (meteor) or several times (arrow rain)
    public class AreaDamageSkill : SkillEffect
    {
        [Header("Damage")]
        [SerializeField] private int damage = 1;
        [SerializeField] private float radius = 1.2f;
        [SerializeField] private float firstHitDelay = 0.5f; // Matches the impact frame
        [SerializeField] private int hitCount = 1;
        [SerializeField] private float hitInterval = 0.25f;
        [SerializeField] private LayerMask hitLayers;
        [SerializeField] private float shakeForce; // 0 = only the shake of each enemy that is hit
        [SerializeField] private GameObject hitVfx; // Optional, spawned on each enemy that is hit
        [SerializeField] private Vector2 hitVfxOffset = new Vector2(0f, 0.3f);

        [Header("Heal")]
        [SerializeField] private int healCaster; // Health the caster gets back at the first hit

        protected override void OnPlay() => StartCoroutine(HitRoutine());

        private IEnumerator HitRoutine()
        {
            yield return new WaitForSeconds(firstHitDelay);

            if (healCaster > 0 && Caster != null) Caster.GetComponent<HealthComponent>().Heal(healCaster);

            for (int i = 0; i < hitCount; ++i)
            {
                DealDamage();
                if (i < hitCount - 1) yield return new WaitForSeconds(hitInterval);
            }
        }

        private void DealDamage()
        {
            CameraShake.Play(Vector2.down, shakeForce);

            // Dropped on one enemy: damage only that enemy, so strikes don't add up on a group
            if (HasFollowTarget)
            {
                if (FollowTarget != null && Caster != null)
                    Hit(FollowTarget, FollowTarget.position - Caster.transform.position);
                return;
            }

            // Push enemies away from the center
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius, hitLayers))
                Hit(hit.transform, hit.transform.position - transform.position);
        }

        private void Hit(Transform enemy, Vector2 direction)
        {
            IDamageable target = enemy.GetComponent<IDamageable>();
            if (target == null || target.IsDead) return;

            target.TakeDamage(damage, direction.normalized);
            if (hitVfx != null) Instantiate(hitVfx, (Vector2)enemy.position + hitVfxOffset, Quaternion.identity);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
