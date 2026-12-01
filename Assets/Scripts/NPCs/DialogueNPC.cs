using Combat;
using Core;
using Player.Party;
using System.Collections;
using UI.HUD;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NPCs
{
    // An NPC the hero can talk to with F. The text is shown by DialogueUI.
    public class DialogueNPC : MonoBehaviour
    {
        [Header("Dialogue")]
        [SerializeField] private string npcName;
        [SerializeField] private Sprite portrait;
        [SerializeField, TextArea] private string[] firstLines;  // First conversation
        [SerializeField, TextArea] private string[] repeatLines; // Every conversation after that

        [Header("Interaction")]
        [SerializeField] private InputActionReference interactAction; // Enabled by DialogueUI
        [SerializeField] private float talkRange = 1.5f;
        [SerializeField] private Animator anim; // Uses unscaled time, so it moves while the game is paused

        [Header("Game start")]
        [SerializeField] private bool talkOnStart; // Talks by itself when the game starts
        [SerializeField] private float startDelay = 0.6f;

        [Header("Gift")]
        [SerializeField] private GameObject giftPrefab; // Optional, dropped once after the first conversation
        [SerializeField] private Vector2 giftOffset = new Vector2(0.9f, -0.4f);

        private static bool introShown; // Static, so Retry (a scene reload) doesn't play the intro again

        private bool hasTalked;
        private bool isPromptShown;

        private static readonly int IsTalkingHash = Animator.StringToHash("IsTalking");

        private IEnumerator Start()
        {
            if (!talkOnStart || introShown) yield break;

            yield return new WaitForSeconds(startDelay);

            // Tries again if the game is stopped by something else. Skipped if the player already pressed F
            while (!hasTalked && !Talk()) yield return null;
            introShown = true;
        }

        private void OnDisable() => ShowPrompt(false);

        private void Update()
        {
            bool canTalk = !GamePause.IsPaused && !DialogueUI.IsBusy && IsHeroNear();
            ShowPrompt(canTalk);

            if (canTalk && interactAction.action.WasPressedThisFrame()) Talk();
        }

        private bool IsHeroNear()
        {
            Transform hero = PartyManager.ActiveHero;
            return hero != null
                && Vector2.Distance(hero.position, transform.position) <= talkRange
                && !hero.GetComponent<HealthComponent>().IsDead;
        }

        private bool Talk()
        {
            string[] lines = hasTalked ? repeatLines : firstLines;
            if (!DialogueUI.TryOpen(npcName, portrait, lines, HandleClosed)) return false;

            ShowPrompt(false);
            anim.SetBool(IsTalkingHash, true);
            return true;
        }

        private void HandleClosed()
        {
            anim.SetBool(IsTalkingHash, false);
            if (hasTalked) return;

            hasTalked = true;
            if (giftPrefab != null)
                Instantiate(giftPrefab, (Vector2)transform.position + giftOffset, Quaternion.identity);
        }

        // Only talks to the UI when the state changes
        private void ShowPrompt(bool show)
        {
            if (show == isPromptShown) return;
            isPromptShown = show;
            DialogueUI.ShowPrompt(show);
        }

        // Domain reload is off in this project, so static values must be reset by hand
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => introShown = false;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, talkRange);
        }
    }
}
