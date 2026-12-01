using Unity.Cinemachine;
using UnityEngine;

namespace Core
{
    // Sends a Cinemachine impulse. The CinemachineCamera needs a CinemachineImpulseListener to react.
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake instance;

        private CinemachineImpulseSource source;

        private void Awake()
        {
            instance = this;
            source = GetComponent<CinemachineImpulseSource>();
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        // direction: where the camera is pushed. force: push distance in world units (1 px = 1/32).
        public static void Play(Vector2 direction, float force)
        {
            if (instance == null || force <= 0f) return;

            // Push randomly if the hit has no direction (attacker on top of the target)
            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Random.insideUnitCircle.normalized;
            instance.source.GenerateImpulseWithVelocity(dir * force);
        }
    }
}
