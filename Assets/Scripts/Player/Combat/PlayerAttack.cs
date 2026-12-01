using Player.Movement;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Combat
{
    [RequireComponent(typeof(PlayerMovement), typeof(Animator))]
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference attackAction;

        [Header("Hitbox")]
        [SerializeField] private int damage = 1;
        [SerializeField] private float attackRange = 0.5f;
        [SerializeField] private float attackRadius = 0.4f;
        [SerializeField] private Vector2 centerOffset = new Vector2(0f, 0.3f);
        [SerializeField] private LayerMask hitLayers;

        private Animator anim;
        private PlayerMovement movement;
        private bool isAttacking;

        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        private void Awake()
        {
            anim = GetComponent<Animator>();
            movement = GetComponent<PlayerMovement>();
        }

        private void OnEnable()
        {
            attackAction.action.Enable();
        }

        private void OnDisable()
        {
            attackAction.action.Disable();
        }

        private void Update()
        {
            if (!isAttacking && attackAction.action.WasPressedThisFrame())
                StartAttack();
        }

        private void StartAttack()
        {
            isAttacking = true;
            movement.CanMove = false;
            anim.SetTrigger(AttackHash);
        }

        private Vector2 Facing()
        {
            float x = anim.GetFloat(MoveXHash);
            float y = anim.GetFloat(MoveYHash);
            if (Mathf.Abs(x) < 0.01f && Mathf.Abs(y) < 0.01f) return Vector2.down;
            return Mathf.Abs(x) > Mathf.Abs(y)
                ? new Vector2(Mathf.Sign(x), 0f)
                : new Vector2(0f, Mathf.Sign(y));
        }

        private Vector2 HitCenter() => (Vector2)transform.position + centerOffset + Facing() * attackRange;

        public void DealDamage()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(HitCenter(), attackRadius, hitLayers);

            foreach (Collider2D hit in hits)
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target == null || target.IsDead) continue;

                Vector2 dir = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                target.TakeDamage(damage, dir);
            }
        }

        public void EndAttack()
        {
            isAttacking = false;
            movement.CanMove = true;
        }

        private void OnDrawGizmosSelected()
        {
            if (anim == null) anim = GetComponent<Animator>();
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(HitCenter(), attackRadius);
        }
    }
}