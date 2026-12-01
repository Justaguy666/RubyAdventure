using Combat;
using Player.Party;
using UnityEngine;

namespace Enemies.AI
{
    [RequireComponent(typeof(HealthComponent), typeof(Rigidbody2D), typeof(Animator))]
    [RequireComponent(typeof(HitReaction))]
    public class EnemyAI : MonoBehaviour
    {
        private enum State { Idle, Chase, Attack }

        [Header("Ranges")]
        [SerializeField] private float detectRange = 4f;
        [SerializeField] private float attackRange = 0.8f;
        [SerializeField] private float loseRange = 6f;

        [Header("Move")]
        [SerializeField] private float moveSpeed = 1.5f;

        [Header("Attack")]
        [SerializeField] private int damage = 1;
        [SerializeField] private float attackCooldown = 1.5f;
        [SerializeField] private float hitRadius = 0.35f;
        [SerializeField] private Vector2 hitOffset = new Vector2(0f, 0.35f);
        [SerializeField] private LayerMask targetLayers;

        private Rigidbody2D rb;
        private Animator anim;
        private HealthComponent health;
        private HitReaction hitReaction;
        private Transform target;
        private HealthComponent targetHealth;

        private State state = State.Idle;
        private float nextAttackTime;
        private Vector2 facing = Vector2.down;

        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int AttackHash = Animator.StringToHash("Attack");

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            health = GetComponent<HealthComponent>();
            hitReaction = GetComponent<HitReaction>();
        }

        private void OnEnable()
        {
            health.OnDamaged += CancelAttack;
            health.OnDamaged += ChaseWhenHit;
        }

        private void OnDisable()
        {
            health.OnDamaged -= CancelAttack;
            health.OnDamaged -= ChaseWhenHit;
        }

        private void Start()
        {
            target = PartyManager.ActiveHero;
            if (target == null) return;
            targetHealth = target.GetComponent<HealthComponent>();
        }

        void Update()
        {
            if (health.IsDead) return;

            UpdateTarget();

            if (target == null || (targetHealth != null && targetHealth.IsDead))
            {
                state = State.Idle;
                anim.SetBool(IsMovingHash, false);
                return;
            }

            float dist = Vector2.Distance(transform.position, target.position);

            switch (state)
            {
                case State.Idle:
                    if (dist <= detectRange) state = State.Chase;
                    break;

                case State.Chase:
                    if (dist > loseRange) state = State.Idle;
                    else if (dist <= attackRange && Time.time >= nextAttackTime) StartAttack();
                    break;

                case State.Attack:
                    break;
            }

            anim.SetBool(IsMovingHash, state == State.Chase && dist > attackRange);
        }

        private void FixedUpdate()
        {
            if (health.IsDead || hitReaction.IsStunned) return;

            if (state == State.Chase && target != null)
            {
                Vector2 dir = (Vector2)target.position - rb.position;
                if (dir.magnitude > attackRange)
                {
                    rb.linearVelocity = dir.normalized * moveSpeed;
                    SetFacing(dir);
                    return;
                }
            }
            rb.linearVelocity = Vector2.zero;
        }

        private void UpdateTarget()
        {
            Transform hero = PartyManager.ActiveHero;
            if (hero == target) return;

            target = hero;
            targetHealth = target != null ? target.GetComponent<HealthComponent>() : null;
        }

        private void StartAttack()
        {
            state = State.Attack;
            nextAttackTime = Time.time + attackCooldown;
            SetFacing((Vector2)target.position - rb.position);
            anim.SetTrigger(AttackHash);
        }

        private void CancelAttack(Vector2 _)
        {
            if (state != State.Attack) return;
            anim.ResetTrigger(AttackHash);
            state = State.Chase;
        }

        // A hit from outside detectRange still wakes the enemy up.
        // loseRange must be longer than the longest shot, or the enemy gives up right away.
        private void ChaseWhenHit(Vector2 _)
        {
            if (state == State.Idle) state = State.Chase;
        }

        private void SetFacing(Vector2 dir)
        {
            facing = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
                ? new Vector2(Mathf.Sign(dir.x), 0f)
                : new Vector2(0f, Mathf.Sign(dir.y));
            anim.SetFloat(MoveXHash, facing.x);
            anim.SetFloat(MoveYHash, facing.y);
        }

        private Vector2 HitCenter() => (Vector2)transform.position + facing * hitOffset;

        public void DealDamage()
        {
            if (health.IsDead) return;
            Collider2D hit = Physics2D.OverlapCircle(HitCenter(), hitRadius, targetLayers);
            if (hit == null) return;

            IDamageable victim = hit.GetComponent<IDamageable>();
            if (victim != null && !victim.IsDead)
            {
                Vector2 dir = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                victim.TakeDamage(damage, dir);
            }
        }

        public void EndAttack()
        {
            if (state == State.Attack) state = State.Chase;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(HitCenter(), hitRadius);
        }
    }
}