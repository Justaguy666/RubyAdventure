using Data;
using Player.Combat;
using Player.Party;
using Player.Skills;
using UnityEngine;

namespace UI.HUD
{
    // Shows the icons of the hero being played and the cooldowns of their skills
    public class SkillBarHUD : MonoBehaviour
    {
        [SerializeField] private SkillSlot basicSlot;
        [SerializeField] private SkillSlot chargeSlot;
        [SerializeField] private SkillSlot skillSlot;
        [SerializeField] private SkillSlot ultimateSlot;

        private PlayerSkill playerSkill;

        private void OnEnable() => PartyManager.OnHeroSwitched += ShowHero;
        private void OnDisable() => PartyManager.OnHeroSwitched -= ShowHero;

        private void Start()
        {
            foreach (SkillSlot slot in new[] { basicSlot, chargeSlot, skillSlot, ultimateSlot })
                slot.SetCooldown(0f, 0f);

            // PartyManager may have sent its first event before this object was enabled
            if (PartyManager.ActiveHero != null) ShowHero(PartyManager.ActiveHero.gameObject);
        }

        private void Update()
        {
            if (playerSkill == null) return;

            UpdateCooldown(chargeSlot, SkillType.Charge);
            UpdateCooldown(skillSlot, SkillType.Skill);
            UpdateCooldown(ultimateSlot, SkillType.Ultimate);
        }

        private void UpdateCooldown(SkillSlot slot, SkillType type) =>
            slot.SetCooldown(playerSkill.GetCooldownRemaining(type), playerSkill.GetCooldown(type));

        private void ShowHero(GameObject hero)
        {
            playerSkill = hero.GetComponent<PlayerSkill>();

            HeroIcons icons = hero.GetComponent<PlayerAttack>().CombatData.Icons;
            basicSlot.SetIcon(icons.basic);
            chargeSlot.SetIcon(icons.charge);
            skillSlot.SetIcon(icons.skill);
            ultimateSlot.SetIcon(icons.ultimate);
        }
    }
}
