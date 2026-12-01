using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    // One icon of the skill bar
    public class SkillSlot : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image cooldownFill; // Image Type: Filled, Radial 360
        [SerializeField] private TMP_Text cooldownText;
        [SerializeField] private GameObject readyGlow; // Optional, shown when the cooldown is over
        [SerializeField] private bool isLocked; // Not playable yet. Untick when it is done
        [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.4f);

        public void SetIcon(Sprite sprite)
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            icon.color = isLocked ? lockedColor : Color.white;
        }

        public void SetCooldown(float remaining, float total)
        {
            bool coolingDown = remaining > 0f && total > 0f;

            if (readyGlow != null && readyGlow.activeSelf == coolingDown) readyGlow.SetActive(!coolingDown);

            cooldownFill.enabled = coolingDown;
            cooldownText.enabled = coolingDown;
            if (!coolingDown) return;

            cooldownFill.fillAmount = remaining / total;
            cooldownText.text = Mathf.CeilToInt(remaining).ToString();
        }
    }
}
