using Audio;
using Combat;
using Player.Party;
using UnityEngine;

namespace Items
{
    // Heals the hero being played when they walk over it. It stays on the ground while their health is full.
    public class HealthPickup : MonoBehaviour
    {
        [Header("Heal")]
        [SerializeField] private int healAmount = 3;
        [SerializeField] private float pickupRadius = 0.5f;
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private GameObject pickupVfx;

        [Header("Lifetime")]
        [SerializeField] private float lifetime = 20f;
        [SerializeField] private float blinkTime = 4f; // Blinks before it disappears

        [Header("Visual")]
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private float bobHeight = 0.06f;
        [SerializeField] private float bobSpeed = 4f;

        private Vector3 visualStart;
        private float timer;

        private void Awake() => visualStart = visual.transform.localPosition;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            visual.transform.localPosition = visualStart + Vector3.up * (Mathf.Abs(Mathf.Sin(timer * bobSpeed)) * bobHeight);
            visual.enabled = timer < lifetime - blinkTime || Mathf.Repeat(timer, 0.3f) < 0.2f;

            TryPickUp();
        }

        private void TryPickUp()
        {
            Transform hero = PartyManager.ActiveHero;
            if (hero == null || Vector2.Distance(hero.position, transform.position) > pickupRadius) return;

            HealthComponent health = hero.GetComponent<HealthComponent>();
            if (health.IsDead || health.CurrentHealth >= health.MaxHealth) return;

            health.Heal(healAmount);
            SfxPlayer.Play(pickupSound);
            if (pickupVfx != null) Instantiate(pickupVfx, hero.position + Vector3.up * 0.3f, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
