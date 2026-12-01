using Combat;
using Core;
using Player.Combat;
using Player.Skills;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Party
{
    public class PartyManager : MonoBehaviour
    {
        [Header("Heroes")]
        [SerializeField] private GameObject[] heroes;

        [Header("Input")]
        [SerializeField] private InputActionReference[] switchActions;

        [Header("Refs")]
        [SerializeField] private CinemachineCamera cam;

        [Header("Cooldowns")]
        [SerializeField] private float switchCooldown = 0.5f;
        [SerializeField] private float autoSwitchDelay = 1f;

        public static Transform ActiveHero { get; private set; }
        public static IReadOnlyList<GameObject> Heroes { get; private set; } // Same order as keys 1-4, used by PartyHUD
        public static event Action<GameObject> OnHeroSwitched;
        public static event Action OnPartyWiped;

        private int activeIndex = 1;
        private float nextSwitchTime;
        private bool isAutoSwitching;

        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        private void Awake()
        {
            Heroes = heroes;

            for (int i = 0; i < heroes.Length; ++i)
            {
                int index = i;
                heroes[i].GetComponent<HealthComponent>().OnDied += () => HandleHeroDied(index);
            }
        }

        private void OnEnable()
        {
            foreach (var action in switchActions)
            {
                action.action.Enable();
            }
        }

        private void OnDisable()
        {
            foreach (var action in switchActions)
            {
                action.action.Disable();
            }
        }

        private void Start()
        {
            foreach (var hero in heroes) hero.SetActive(false);
            Activate(0, null);
        }

        private void Update()
        {
            if (GamePause.IsPaused) return;

            for (int i = 0; i < switchActions.Length && i < heroes.Length; ++i)
            {
                if (switchActions[i].action.WasPressedThisFrame())
                {
                    TrySwitch(i);
                    break;
                }
            }
        }

        private void HandleHeroDied(int deadIndex)
        {
            if (deadIndex != activeIndex) return;
            StartCoroutine(AutoSwitchAfterDeath(deadIndex));
        }

        private IEnumerator AutoSwitchAfterDeath(int deadIndex)
        {
            isAutoSwitching = true;
            yield return new WaitForSeconds(autoSwitchDelay);

            int next = FindNextAlive(deadIndex);
            if (next < 0)
            {
                isAutoSwitching = false;
                OnPartyWiped?.Invoke();
                yield break;
            }

            nextSwitchTime = Time.time + switchCooldown;
            Activate(next, heroes[deadIndex]);
            isAutoSwitching = false;
        }

        private int FindNextAlive(int startIndex)
        {
            for (int i = 1; i < heroes.Length; ++i)
            {
                int index = (startIndex + i) % heroes.Length;
                if (!heroes[index].GetComponent<HealthComponent>().IsDead) return index;
            }
            return -1;
        }

        private void TrySwitch(int index)
        {
            if (isAutoSwitching) return;

            if (index == activeIndex || Time.time < nextSwitchTime) return;

            GameObject current = heroes[activeIndex];
            GameObject next = heroes[index];

            if (next.GetComponent<HealthComponent>().IsDead) return;
            if (current.GetComponent<HealthComponent>().IsDead == false)
            {
                if (current.GetComponent<PlayerAttack>().IsAttacking) return;
                if (current.GetComponent<PlayerSkill>().IsCasting) return;
                if (current.GetComponent<PlayerCharge>().IsCharging) return;
                if (current.GetComponent<HitReaction>().IsStunned) return;
            }

            nextSwitchTime = Time.time + switchCooldown;
            Activate(index, current);
        }

        private void Activate(int index, GameObject previous)
        {
            GameObject next  = heroes[index];

            if (previous != null)
            {
                next.transform.position = previous.transform.position;
                Animator prevAnim = previous.GetComponent<Animator>();
                float x = prevAnim.GetFloat(MoveXHash);
                float y = prevAnim.GetFloat(MoveYHash);

                previous.SetActive(false);
                next.SetActive(true);

                Animator nextAnim = next.GetComponent<Animator>();
                nextAnim.SetFloat(MoveXHash, x);
                nextAnim.SetFloat(MoveYHash, y);
            }
            else
            {
                next.SetActive(true);
            }

            activeIndex = index;
            ActiveHero = next.transform;

            if (cam != null)
            {
                cam.Follow = ActiveHero;
                cam.PreviousStateIsValid = false;
            }

            OnHeroSwitched?.Invoke(next);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            ActiveHero = null;
            Heroes = null;
            OnHeroSwitched = null;
        }
    }
}
