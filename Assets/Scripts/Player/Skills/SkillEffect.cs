using Player.Combat;
using UnityEngine;

namespace Player.Skills
{
    // Base of every skill prefab: plays the sprites, then destroys itself.
    // Each child class adds its own gameplay (damage, shield, buff).
    public abstract class SkillEffect : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float fps = 12f;

        [Header("Duration")]
        [SerializeField] private float duration; // 0 = the length of the animation
        [SerializeField] private int loopStart;  // Frames loopStart..loopEnd repeat until the ending has to play
        [SerializeField] private int loopEnd;    // 0 = no loop

        protected GameObject Caster { get; private set; }
        protected SpriteRenderer Visual => visual;
        protected float Duration => duration > 0f ? duration : frames.Length / fps;

        protected bool HasFollowTarget { get; private set; } // Stays true after the target is destroyed
        protected Transform FollowTarget { get; private set; }

        private float timer;

        // Called by PlayerSkill right after Instantiate
        public void Play(GameObject caster)
        {
            Caster = caster;
            OnPlay();
        }

        // Optional, called before Play: the effect stays on this target
        public void Follow(Transform target)
        {
            FollowTarget = target;
            HasFollowTarget = true;
        }

        protected abstract void OnPlay();

        protected Vector2 CasterFacing() => Caster.GetComponent<PlayerAttack>().Facing();

        protected virtual void Update()
        {
            timer += Time.deltaTime;
            if (FollowTarget != null) transform.position = FollowTarget.position;

            if (timer >= Duration)
            {
                Destroy(gameObject);
                return;
            }

            int index = CurrentFrame();
            visual.enabled = index < frames.Length;
            if (visual.enabled) visual.sprite = frames[index];
        }

        private int CurrentFrame()
        {
            int index = Mathf.FloorToInt(timer * fps);
            if (loopEnd <= 0 || index <= loopEnd) return index;

            // Ending: the last frames finish exactly when the effect ends
            float endingStart = Duration - (frames.Length - loopEnd - 1) / fps;
            if (timer >= endingStart)
                return Mathf.Min(loopEnd + 1 + Mathf.FloorToInt((timer - endingStart) * fps), frames.Length - 1);

            return loopStart + (index - loopStart) % (loopEnd - loopStart + 1);
        }
    }
}
