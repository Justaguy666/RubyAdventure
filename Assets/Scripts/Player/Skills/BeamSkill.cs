using Combat;
using Core;
using System.Collections;
using UnityEngine;

namespace Player.Skills
{
    // A straight beam in front of the caster that goes through every enemy
    public class BeamSkill : SkillEffect
    {
        [Header("Shape")]
        [SerializeField] private float length = 7.3f;
        [SerializeField] private float width = 1f;
        [SerializeField] private Vector2 originOffset = new Vector2(0f, 0.15f); // Middle of the feet collider, like projectiles
        [SerializeField] private float startDistance = 0.3f;
        [SerializeField] private float visualHeight = 0.2f;

        [Header("Damage")]
        [SerializeField] private int damage = 2;
        [SerializeField] private float firstHitDelay = 0.1f;
        [SerializeField] private int hitCount = 1;
        [SerializeField] private float hitInterval = 0.2f;
        [SerializeField] private LayerMask hitLayers;
        [SerializeField] private GameObject hitVfx;
        [SerializeField] private Vector2 hitVfxOffset = new Vector2(0f, 0.3f);
        [SerializeField] private float shakeForce = 0.15f;

        private Vector2 direction;

        protected override void OnPlay()
        {
            direction = CasterFacing();
            transform.position = (Vector2)Caster.transform.position + originOffset + direction * startDistance;
            transform.rotation = Quaternion.Euler(0f, 0f, Angle);
            Visual.transform.position = transform.position + Vector3.up * visualHeight;

            StartCoroutine(HitRoutine());
        }

        private float Angle => Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        private IEnumerator HitRoutine()
        {
            yield return new WaitForSeconds(firstHitDelay);

            for (int i = 0; i < hitCount; ++i)
            {
                DealDamage();
                if (i < hitCount - 1) yield return new WaitForSeconds(hitInterval);
            }
        }

        private void DealDamage()
        {
            CameraShake.Play(direction, shakeForce);

            Vector2 center = (Vector2)transform.position + direction * (length * 0.5f);
            foreach (Collider2D hit in Physics2D.OverlapBoxAll(center, new Vector2(length, width), Angle, hitLayers))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target == null || target.IsDead) continue;

                target.TakeDamage(damage, direction);
                if (hitVfx != null)
                    Instantiate(hitVfx, (Vector2)hit.transform.position + hitVfxOffset, Quaternion.identity);
            }
        }
    }
}
