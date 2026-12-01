using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    // One skill in the info panel
    public class SkillInfoRow : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;

        public void Show(Sprite sprite, string titleText, string descriptionText)
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            title.text = titleText;
            description.text = descriptionText;
        }
    }
}
