using Audio;
using Combat;
using Core;
using Data;
using Player.Combat;
using Player.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Skills
{
    public enum SkillType { Skill, Ultimate, Charge }

    // Casts the hero's skill and ultimate. What they do is in the prefabs set in HeroCombatData.
    [RequireComponent(typeof(PlayerAttack), typeof(PlayerMovement), typeof(Animator))]
    [RequireComponent(typeof(HealthComponent), typeof(HitReaction))]
    public class PlayerSkill : MonoBehaviour
    {
        [SerializeField] private InputActionReference skillAction;
        [SerializeField] private InputActionReference ultimateAction;
        [SerializeField] private LayerMask enemyLayers;

        public bool IsCasting { get; private set; }

        private PlayerAttack attack;
        private PlayerMovement movement;
        private Animator anim;
        private HealthComponent health;
        private HitReaction hitReaction;
        private PlayerCharge charge;
        private SkillType castingType;
        private readonly float[] readyTimes = new float[3]; // One per SkillType

        private static readonly int SkillHash = Animator.StringToHash("Skill");

        private void Awake()
        {
            attack = GetComponent<PlayerAttack>();
            movement = GetComponent<PlayerMovement>();
            anim = GetComponent<Animator>();
            health = GetComponent<HealthComponent>();
            hitReaction = GetComponent<HitReaction>();
            charge = GetComponent<PlayerCharge>();
        }

        private void OnEnable()
        {
            skillAction.action.Enable();
            ultimateAction.action.Enable();
            health.OnDamaged += CancelCast;
        }

        private void OnDisable()
        {
            skillAction.action.Disable();
            ultimateAction.action.Disable();
            health.OnDamaged -= CancelCast;
            CancelCast(Vector2.zero);
        }

        private void Update()
        {
            if (GamePause.IsPaused) return;

            if (skillAction.action.WasPressedThisFrame()) TryCast(SkillType.Skill);
            else if (ultimateAction.action.WasPressedThisFrame()) TryCast(SkillType.Ultimate);
        }

        public float GetCooldown(SkillType type) => GetData(type).cooldown;

        // Uses Time.time, so it keeps counting while the hero is inactive
        public float GetCooldownRemaining(SkillType type) => Mathf.Max(0f, readyTimes[(int)type] - Time.time);

        public bool IsReady(SkillType type) =>
            GetData(type).effectPrefab != null && GetCooldownRemaining(type) <= 0f;

        private SkillData GetData(SkillType type)
        {
            switch (type)
            {
                case SkillType.Ultimate: return attack.CombatData.Ultimate;
                case SkillType.Charge: return attack.CombatData.Charge;
                default: return attack.CombatData.Skill;
            }
        }

        private void TryCast(SkillType type)
        {
            if (health.IsDead || hitReaction.IsStunned) return;
            if (IsCasting || attack.IsAttacking || charge.IsCharging || !IsReady(type)) return;

            SkillData data = GetData(type);
            if (data.requiresTarget && FindNearestEnemy(data.castRange) == null) return; // Don't waste the cooldown

            castingType = type;
            IsCasting = true;
            movement.CanMove = false;
            if (data.castProtection > 0f) health.BlockDamage(data.castProtection);

            attack.SnapFacing();
            anim.SetTrigger(SkillHash);
        }

        // Animation event on the cast frame. The cooldown starts here, so a cast that gets interrupted costs nothing
        public void CastSkill()
        {
            if (IsCasting) SpawnEffect(castingType);
        }

        // Starts the cooldown and creates the effect. PlayerCharge also uses it
        public void SpawnEffect(SkillType type)
        {
            SkillData data = GetData(type);
            readyTimes[(int)type] = Time.time + data.cooldown;
            SfxPlayer.Play(data.castSound);

            SkillEffect effect = Instantiate(data.effectPrefab, FindCastPosition(data), Quaternion.identity);
            effect.Play(gameObject);
        }

        // Animation event on the last frame
        public void EndCast()
        {
            if (!IsCasting) return;
            IsCasting = false;
            movement.CanMove = true;
        }

        private void CancelCast(Vector2 _)
        {
            if (!IsCasting) return;
            anim.ResetTrigger(SkillHash);
            EndCast();
        }

        private Vector2 FindCastPosition(SkillData data)
        {
            Vector2 origin = transform.position;
            if (data.castOnSelf) return origin;

            Transform target = FindNearestEnemy(data.castRange);
            return target != null ? (Vector2)target.position : origin + attack.Facing() * data.noTargetDistance;
        }

        private Transform FindNearestEnemy(float range)
        {
            Vector2 origin = transform.position;
            Transform best = null;
            float bestDistance = float.MaxValue;

            foreach (Collider2D hit in Physics2D.OverlapCircleAll(origin, range, enemyLayers))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target == null || target.IsDead) continue;

                float distance = Vector2.Distance(origin, hit.transform.position);
                if (distance >= bestDistance) continue;

                bestDistance = distance;
                best = hit.transform;
            }
            return best;
        }
    }
}
