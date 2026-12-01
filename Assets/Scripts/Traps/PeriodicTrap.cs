using UnityEngine;

namespace Traps
{
    // Turns on and off by itself (spikes, fire). It only does damage on the dangerous frames
    public class PeriodicTrap : Trap
    {
        [Header("Cycle")]
        [SerializeField] private float restTime = 1f; // Time on frame 0 before the next cycle
        [SerializeField] private float startOffset;   // Different on each trap, so they don't all move together
        [SerializeField] private int firstDangerFrame = 8;
        [SerializeField] private int lastDangerFrame = 11;

        private float timer;

        private void Start() => timer = startOffset;

        private void Update()
        {
            timer += Time.deltaTime;

            float cycle = restTime + frames.Length / fps;
            float animationTime = Mathf.Repeat(timer, cycle) - restTime;
            int index = animationTime < 0f ? 0 : Mathf.FloorToInt(animationTime * fps);

            ShowFrame(index);
            if (index >= firstDangerFrame && index <= lastDangerFrame) TryHit();
        }
    }
}
