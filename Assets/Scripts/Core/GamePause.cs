using UnityEngine;

namespace Core
{
    // Pause for menus. Hit-stop also sets timeScale to 0, so input scripts check IsPaused instead of timeScale.
    public static class GamePause
    {
        public static bool IsPaused { get; private set; }

        // Returns false if the game is already stopped, for example by Game Over
        public static bool TryPause()
        {
            if (IsPaused) return false;

            HitStop.Cancel(); // Otherwise the end of the hit-stop would resume the game behind the menu
            if (Time.timeScale == 0f) return false;

            IsPaused = true;
            Time.timeScale = 0f;
            return true;
        }

        public static void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            Time.timeScale = 1f;
        }

        // Domain reload is off in this project, so static values must be reset by hand
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => IsPaused = false;
    }
}
