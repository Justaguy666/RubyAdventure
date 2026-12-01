using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    // One portrait slot. It only draws what PartyHUD tells it to.
    public class PartySlot : MonoBehaviour
    {
        [SerializeField] private Image portrait;
        [SerializeField] private GameObject activeFrame;
        [SerializeField] private TMP_Text keyLabel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private GameObject ultimateGlow; // Shown when this hero's ultimate is ready

        [Header("Look")]
        [SerializeField] private Color deadColor = new Color(0.3f, 0.3f, 0.35f);
        [SerializeField, Range(0f, 1f)] private float idleAlpha = 0.85f;
        [SerializeField, Range(0f, 1f)] private float deadAlpha = 0.5f;

        public void Setup(Sprite sprite, int keyNumber)
        {
            portrait.sprite = sprite;
            portrait.enabled = sprite != null;
            keyLabel.text = keyNumber.ToString();
        }

        public void SetUltimateReady(bool isReady)
        {
            if (ultimateGlow.activeSelf != isReady) ultimateGlow.SetActive(isReady);
        }

        public void SetState(bool isActive, bool isDead)
        {
            activeFrame.SetActive(isActive && !isDead);
            portrait.color = isDead ? deadColor : Color.white;
            group.alpha = isDead ? deadAlpha : (isActive ? 1f : idleAlpha);
        }
    }
}
