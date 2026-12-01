using Audio;
using Combat;
using Core;
using Data;
using Player.Movement;
using Player.Skills;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Combat
{
    [RequireComponent(typeof(PlayerMovement), typeof(Animator))]
    [RequireComponent(typeof(HealthComponent), typeof(HitReaction))]
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference attackAction;

        [Header("Combo")]
        [SerializeField] private HeroCombatData combatData; // Damage, range and radius of each hit
        [SerializeField] private float comboWindow = 0.35f; // Time after a hit ends when the next press still continues the combo

        [Header("Hitbox")]
        [SerializeField] private Vector2 centerOffset = new Vector2(0f, 0.3f);
        [SerializeField] private LayerMask hitLayers;

        [Header("Ranged")]
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Vector2 muzzleOffset = new Vector2(0f, 0.3f);
        [SerializeField] private float muzzleDistance = 0.2f; // Small, so a shot can't start on the other side of a wall

        [Header("Feedback")]
        [SerializeField] private GameObject hitVfx; // Spawned on each enemy hit by a melee attack
        [SerializeField] private Vector2 hitVfxOffset = new Vector2(0f, 0.3f); // Moves the effect from the feet pivot to the body
        [SerializeField] private AudioClip[] attackSounds; // One random clip per attack
        [SerializeField, Range(0f, 1f)] private float attackVolume = 0.6f;

        public bool IsAttacking => isAttacking;
        public HeroCombatData CombatData => combatData;

        private Animator anim;
        private PlayerMovement movement;
        private HealthComponent health;
        private HitReaction hitReaction;
        private PlayerSkill skill;
        private PlayerCharge charge;
        private float damageMultiplier = 1f;
        private float buffEndTime;
        private bool isAttacking;
        private int comboStep;          // Hit being played (0 = first)
        private bool nextHitQueued;     // Attack was pressed during the current hit
        private float comboExpireTime;  // After this time the combo starts again from the first hit

        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int ComboStepHash = Animator.StringToHash("ComboStep");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        private void Awake()
        {
            anim = GetComponent<Animator>();
            movement = GetComponent<PlayerMovement>();
            health = GetComponent<HealthComponent>();
            hitReaction = GetComponent<HitReaction>();
            skill = GetComponent<PlayerSkill>();
            charge = GetComponent<PlayerCharge>();
        }

        private void OnEnable()
        {
            attackAction.action.Enable();
            health.OnDamaged += CancelAttack;
        }

        private void OnDisable()
        {
            attackAction.action.Disable();
            health.OnDamaged -= CancelAttack;
            CancelAttack(Vector2.zero);
        }

        private void Update()
        {
            if (GamePause.IsPaused || health.IsDead || hitReaction.IsStunned) return;
            if (skill.IsCasting || charge.IsCharging) return;

            if (attackAction.action.WasPressedThisFrame())
                PressAttack();
        }

        private void PressAttack()
        {
            if (isAttacking)
            {
                // Remember the press: EndAttack plays the next hit
                nextHitQueued = true;
                return;
            }

            bool continueCombo = Time.time <= comboExpireTime && HasNextStep();
            StartAttack(continueCombo ? comboStep + 1 : 0);
        }

        private bool HasNextStep() => comboStep + 1 < combatData.ComboCount;

        private void StartAttack(int step)
        {
            comboStep = step;
            nextHitQueued = false;
            isAttacking = true;
            movement.CanMove = false;

            SnapFacing();

            // The Animator uses ComboStep to choose Attack, Attack2, Attack3 or Attack4
            anim.SetInteger(ComboStepHash, step);
            anim.SetTrigger(AttackHash);
        }

        private void CancelAttack(Vector2 _)
        {
            if (!isAttacking) return;
            anim.ResetTrigger(AttackHash);
            FinishAttack();
            comboExpireTime = 0f; // Being hit breaks the combo
        }

        // Before the first move, MoveX/MoveY are (0, 0): the blend tree mixes all 4 direction clips
        // and calls their events 4 times. Setting one clear direction keeps a single clip.
        public void SnapFacing()
        {
            Vector2 facing = Facing();
            anim.SetFloat(MoveXHash, facing.x);
            anim.SetFloat(MoveYHash, facing.y);
        }

        public void ApplyDamageBuff(float multiplier, float duration)
        {
            damageMultiplier = multiplier;
            buffEndTime = Time.time + duration;
        }

        private int GetDamage(AttackStepData step) =>
            Mathf.RoundToInt(step.damage * (Time.time < buffEndTime ? damageMultiplier : 1f));

        public Vector2 Facing()
        {
            float x = anim.GetFloat(MoveXHash);
            float y = anim.GetFloat(MoveYHash);
            if (Mathf.Abs(x) < 0.01f && Mathf.Abs(y) < 0.01f) return Vector2.down;
            return Mathf.Abs(x) > Mathf.Abs(y)
                ? new Vector2(Mathf.Sign(x), 0f)
                : new Vector2(0f, Mathf.Sign(y));
        }

        private Vector2 HitCenter(AttackStepData step) =>
            (Vector2)transform.position + centerOffset + Facing() * step.range;

        public void DealDamage()
        {
            // Called on the strike frame, so the sound matches the swing even when it misses
            SfxPlayer.PlayRandom(attackSounds, attackVolume);

            AttackStepData step = combatData.GetStep(comboStep);

            Projectile prefab = step.projectileOverride != null ? step.projectileOverride : projectilePrefab;
            if (prefab != null)
            {
                Vector2 dir = Facing();
                Vector2 spawnPos = (Vector2)transform.position + muzzleOffset + dir * muzzleDistance;
                Projectile p = Instantiate(prefab, spawnPos, Quaternion.identity);
                p.Launch(dir, GetDamage(step));
                return;
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(HitCenter(step), step.radius, hitLayers);

            foreach (Collider2D hit in hits)
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target == null || target.IsDead) continue;

                Vector2 dir = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                target.TakeDamage(GetDamage(step), dir);

                if (hitVfx != null)
                {
                    Vector2 vfxPos = (Vector2)hit.transform.position + hitVfxOffset;
                    Instantiate(hitVfx, vfxPos, Quaternion.identity);
                }
            }
        }

        // Animation event on the last frame of every attack clip
        public void EndAttack()
        {
            if (!isAttacking) return;

            if (nextHitQueued && HasNextStep())
            {
                StartAttack(comboStep + 1);
                return;
            }

            FinishAttack();
            comboExpireTime = Time.time + comboWindow;
            charge.TryStart(); // The button is still held: start charging
        }

        private void FinishAttack()
        {
            isAttacking = false;
            nextHitQueued = false;
            movement.CanMove = true;
        }
    }
}