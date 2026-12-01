using Combat;
using Core;
using Player.Combat;
using Player.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Skills
{
    // Charged attack. A quick press is still a normal hit; if the button is still held
    // when the hit ends, the hero starts charging. Releasing a full charge casts it.
    [RequireComponent(typeof(PlayerAttack), typeof(PlayerSkill), typeof(PlayerMovement))]
    [RequireComponent(typeof(Animator), typeof(HealthComponent))]
    public class PlayerCharge : MonoBehaviour
    {
        private enum State { None, Charging, Releasing }

        [SerializeField] private InputActionReference attackAction;
        [SerializeField] private float chargeTime = 0.5f; // Same length as the ChargeStart clips

        public bool IsCharging => state != State.None;

        private PlayerAttack attack;
        private PlayerSkill skill;
        private PlayerMovement movement;
        private Animator anim;
        private HealthComponent health;
        private State state;
        private float heldTime;

        private static readonly int ChargeHash = Animator.StringToHash("Charge");
        private static readonly int ReleaseHash = Animator.StringToHash("ChargeRelease");
        private static readonly int CancelHash = Animator.StringToHash("ChargeCancel");

        private void Awake()
        {
            attack = GetComponent<PlayerAttack>();
            skill = GetComponent<PlayerSkill>();
            movement = GetComponent<PlayerMovement>();
            anim = GetComponent<Animator>();
            health = GetComponent<HealthComponent>();
        }

        private void OnEnable() => health.OnDamaged += Interrupt;

        private void OnDisable()
        {
            health.OnDamaged -= Interrupt;
            Interrupt(Vector2.zero);
        }

        // Called by PlayerAttack when a hit ends
        public void TryStart()
        {
            if (attackAction.action.IsPressed()) StartCharging();
        }

        private void StartCharging()
        {
            if (IsCharging || !skill.IsReady(SkillType.Charge)) return;

            state = State.Charging;
            heldTime = 0f;
            movement.CanMove = false;

            ResetTriggers();
            attack.SnapFacing();
            anim.SetTrigger(ChargeHash);
        }

        private void Update()
        {
            if (GamePause.IsPaused || state != State.Charging) return;

            heldTime += Time.deltaTime;
            if (!attackAction.action.IsPressed()) StopHolding();
        }

        private void StopHolding()
        {
            if (heldTime >= chargeTime)
            {
                state = State.Releasing;
                anim.SetTrigger(ReleaseHash);
                return;
            }

            // Released too early: no effect and no cooldown
            anim.SetTrigger(CancelHash);
            Finish();
        }

        // Animation event in the ChargeRelease clips
        public void ReleaseCharge()
        {
            if (state == State.Releasing) skill.SpawnEffect(SkillType.Charge);
        }

        // Animation event on the last frame of the ChargeEnd clips
        public void EndCharge()
        {
            if (state == State.Releasing) Finish();
        }

        private void Interrupt(Vector2 _)
        {
            if (!IsCharging) return;
            ResetTriggers();
            Finish();
        }

        private void Finish()
        {
            state = State.None;
            movement.CanMove = true;
        }

        private void ResetTriggers()
        {
            anim.ResetTrigger(ChargeHash);
            anim.ResetTrigger(ReleaseHash);
            anim.ResetTrigger(CancelHash);
        }
    }
}
