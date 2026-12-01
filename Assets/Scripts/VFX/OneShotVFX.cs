using UnityEngine;

namespace VFX
{
    // Plays a list of sprites once, then destroys itself. No Animator needed.
    [RequireComponent(typeof(SpriteRenderer))]
    public class OneShotVFX : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float fps = 40f;

        private SpriteRenderer sr;
        private float timer;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            if (frames.Length > 0) sr.sprite = frames[0];
        }

        private void Update()
        {
            // Unscaled time: the effect still plays during hit-stop
            timer += Time.unscaledDeltaTime;
            int index = Mathf.FloorToInt(timer * fps);

            if (index >= frames.Length)
            {
                Destroy(gameObject);
                return;
            }
            sr.sprite = frames[index];
        }
    }
}
