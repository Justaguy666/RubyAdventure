using Audio;
using UnityEngine;

namespace Traps
{
    // Waits open (frame 0), snaps shut when stepped on, then opens again after a while
    public class BearTrap : Trap
    {
        [Header("Snap")]
        [SerializeField] private float resetTime = 4f;
        [SerializeField] private AudioClip snapSound;

        private bool isClosed;
        private float closedTime;

        private void Update()
        {
            if (!isClosed)
            {
                if (TryHit()) Snap();
                return;
            }

            closedTime += Time.deltaTime;
            ShowFrame(1 + Mathf.FloorToInt(closedTime * fps)); // Stops on the last frame

            if (closedTime >= resetTime)
            {
                isClosed = false;
                ShowFrame(0);
            }
        }

        private void Snap()
        {
            isClosed = true;
            closedTime = 0f;
            SfxPlayer.Play(snapSound);
        }
    }
}
