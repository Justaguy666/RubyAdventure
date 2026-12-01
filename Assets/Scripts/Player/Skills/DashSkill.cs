using Combat;
using Player.Movement;
using System.Collections.Generic;
using UnityEngine;

namespace Player.Skills
{
    // The caster dashes forward behind a shield: no damage taken, each enemy on the way is hit once
    public class DashSkill : SkillEffect
    {
        [Header("Dash")]
        [SerializeField] private float speed = 9f;
        [SerializeField] private int damage = 3;
        [SerializeField] private float hitRadius = 0.7f;
        [SerializeField] private LayerMask hitLayers;
        [SerializeField] private float visualHeight = 0.3f;

        private readonly HashSet<Collider2D> alreadyHit = new HashSet<Collider2D>();
        private Vector2 direction;

        protected override void OnPlay()
        {
            direction = CasterFacing();
            Visual.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            Caster.GetComponent<PlayerMovement>().Dash(direction * speed, Duration);
            Caster.GetComponent<HealthComponent>().BlockDamage(Duration);
            FollowCaster();
        }

        private void FixedUpdate()
        {
            if (Caster == null) return;

            Vector2 center = (Vector2)Caster.transform.position + direction * 0.3f;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, hitRadius, hitLayers))
            {
                if (!alreadyHit.Add(hit)) continue;

                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null && !target.IsDead) target.TakeDamage(damage, direction);
            }
        }

        private void LateUpdate() => FollowCaster();

        private void FollowCaster()
        {
            if (Caster == null) return;
            transform.position = Caster.transform.position;
            Visual.transform.position = transform.position + Vector3.up * visualHeight;
        }
    }
}
