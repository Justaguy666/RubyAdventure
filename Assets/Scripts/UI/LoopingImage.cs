using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    // Loops sprites on a UI Image, for example the glow of a ready ultimate
    [RequireComponent(typeof(Image))]
    public class LoopingImage : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float fps = 10f;

        private Image image;

        private void Awake() => image = GetComponent<Image>();

        // Uses unscaled time, so every glow is on the same frame and keeps moving while the game is paused
        private void Update()
        {
            if (frames.Length > 0)
                image.sprite = frames[Mathf.FloorToInt(Time.unscaledTime * fps) % frames.Length];
        }
    }
}
