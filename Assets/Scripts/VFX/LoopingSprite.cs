using UnityEngine;

namespace VFX
{
    // Loops a list of sprites, for example on a flying projectile. No Animator needed.
    [RequireComponent(typeof(SpriteRenderer))]
    public class LoopingSprite : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float fps = 12f;

        private SpriteRenderer sr;
        private float timer;

        private void Awake() => sr = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (frames.Length == 0) return;

            timer += Time.deltaTime;
            sr.sprite = frames[Mathf.FloorToInt(timer * fps) % frames.Length];
        }
    }
}
