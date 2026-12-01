using UnityEngine;

namespace Core
{
    // Freezes the game for a few frames on hit. One instance lives on PF_GameFeel.
    public class HitStop : MonoBehaviour
    {
        private static HitStop instance;

        private bool isStopped;
        private float resumeTime;

        private void Awake() => instance = this;

        private void OnDisable()
        {
            // Never leave the game frozen when the scene reloads
            if (isStopped) Resume();
            if (instance == this) instance = null;
        }

        // Unscaled time keeps running while timeScale is 0
        private void Update()
        {
            if (isStopped && Time.unscaledTime >= resumeTime) Resume();
        }

        public static void Play(float duration)
        {
            if (instance == null || duration <= 0f) return;
            instance.Stop(duration);
        }

        // Ends the freeze right away, used before opening a menu
        public static void Cancel()
        {
            if (instance != null && instance.isStopped) instance.Resume();
        }

        private void Stop(float duration)
        {
            // timeScale is already 0 for another reason (Game Over): don't touch it
            if (!isStopped && Time.timeScale == 0f) return;

            // Several hits in one swing share a single freeze, they don't add up
            resumeTime = isStopped ? Mathf.Max(resumeTime, Time.unscaledTime + duration)
                                   : Time.unscaledTime + duration;
            isStopped = true;
            Time.timeScale = 0f;
        }

        private void Resume()
        {
            isStopped = false;
            Time.timeScale = 1f;
        }
    }
}
