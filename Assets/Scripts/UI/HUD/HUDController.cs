using UnityEngine;
using Player.Party;
using Combat;
using UnityEngine.UI;

namespace UI.HUD
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private HealthBar playerBar;
        [SerializeField] private Image playerPortrait; // Face inside the round slot of the HP bar

        private void OnEnable() => PartyManager.OnHeroSwitched += HandleHeroSwitched;
        private void OnDisable() => PartyManager.OnHeroSwitched -= HandleHeroSwitched;

        private void HandleHeroSwitched(GameObject hero)
        {
            if (hero.TryGetComponent(out HealthComponent health))
            {
                playerBar.SetTarget(health);
            }

            // Same face as the party slots. A Mask on the parent cuts it into a circle
            if (playerPortrait != null)
            {
                Sprite face = hero.TryGetComponent(out HeroInfo info) ? info.Portrait : null;
                playerPortrait.sprite = face;
                playerPortrait.enabled = face != null;
            }
        }
    }
}

