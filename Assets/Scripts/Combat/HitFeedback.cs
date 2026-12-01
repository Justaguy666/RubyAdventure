using Audio;
using Core;
using UnityEngine;

namespace Combat
{
    // Sound, hit-stop and camera shake when this object takes damage.
    // It listens to HealthComponent, so melee hits and projectiles both trigger it.
    [RequireComponent(typeof(HealthComponent))]
    public class HitFeedback : MonoBehaviour
    {
        [SerializeField] private AudioClip hitSound;
        [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;
        [SerializeField] private float hitStopDuration = 0.05f;
        [SerializeField] private float shakeForce = 0.08f; // About 2-3 px at 32 PPU

        private HealthComponent health;

        private void Awake() => health = GetComponent<HealthComponent>();
        private void OnEnable() => health.OnDamaged += HandleDamaged;
        private void OnDisable() => health.OnDamaged -= HandleDamaged;

        private void HandleDamaged(Vector2 hitDirection)
        {
            SfxPlayer.Play(hitSound, hitVolume);
            CameraShake.Play(hitDirection, shakeForce);
            HitStop.Play(hitStopDuration);
        }
    }
}
