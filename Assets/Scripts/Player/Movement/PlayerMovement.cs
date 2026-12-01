using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Movement
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference runAction;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3f;
        [SerializeField] private float runMultiplier = 1.6f; // Run = Walk * RunMultiplier

        // Other system references
        public bool CanMove { get; set; } = true;

        private Rigidbody2D rb;
        private Animator anim;
        private Vector2 moveInput;
        private bool isRunning;

        // Cache the hash for the animator parameters to improve performance
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");

        // Awake -> OnEnable -> Start -> FixedUpdate -> Update -> LateUpdate -> OnDisable -> OnDestroy
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            runAction.action.Enable();
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
            runAction.action.Disable();
        }

        private void Update()
        {
            moveInput = CanMove ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            isRunning = runAction.action.IsPressed();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (!CanMove)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            float speed = walkSpeed * (isRunning ? runMultiplier : 1f);
            rb.linearVelocity = moveInput.normalized * speed;
        }

        private void UpdateAnimator()
        {
            bool moving = moveInput.sqrMagnitude > 0.01f;

            if (moving)
            {
                Vector2 dir = moveInput;

                if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
                {
                    dir = new Vector2(Mathf.Sign(dir.x), 0f);
                }
                else
                {
                    dir = new Vector2(0f, Mathf.Sign(dir.y));
                }

                anim.SetFloat(MoveXHash, dir.x);
                anim.SetFloat(MoveYHash, dir.y);
            }

            anim.SetBool(IsMovingHash, moving);
            anim.SetBool(IsRunningHash, moving && isRunning);
        }
    }
}