using Core;
using Data;
using Player.Combat;
using Player.Party;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.HUD
{
    // Press I to open or close the skill list of the hero being played. The game is paused while it is open.
    // This script stays on an active object; only the panel child is turned on and off.
    public class SkillInfoPanel : MonoBehaviour
    {
        [SerializeField] private InputActionReference toggleAction;
        [SerializeField] private GameObject panel;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text heroName;

        [Header("Rows")]
        [SerializeField] private SkillInfoRow basicRow;
        [SerializeField] private SkillInfoRow chargeRow;
        [SerializeField] private SkillInfoRow skillRow;
        [SerializeField] private SkillInfoRow ultimateRow;

        private void OnEnable() => toggleAction.action.Enable();

        private void OnDisable()
        {
            toggleAction.action.Disable();
            Close(); // Never leave the game paused when the scene reloads
        }

        private void Start() => panel.SetActive(false);

        private void Update()
        {
            if (toggleAction.action.WasPressedThisFrame()) Toggle();
        }

        private void Toggle()
        {
            if (panel.activeSelf) Close();
            else Open();
        }

        private void Open()
        {
            Transform hero = PartyManager.ActiveHero;
            if (hero == null || !GamePause.TryPause()) return;

            Fill(hero);
            panel.SetActive(true);
        }

        private void Close()
        {
            if (!panel.activeSelf) return;
            panel.SetActive(false);
            GamePause.Resume();
        }

        private void Fill(Transform hero)
        {
            HeroCombatData data = hero.GetComponent<PlayerAttack>().CombatData;
            HeroTexts texts = data.Texts;
            HeroIcons icons = data.Icons;

            heroName.text = texts.heroName;
            portrait.sprite = hero.GetComponent<HeroInfo>().Portrait;

            basicRow.Show(icons.basic, $"{texts.basic.title} [LMB]", texts.basic.description);
            chargeRow.Show(icons.charge, Title(texts.charge, "Hold", data.Charge), texts.charge.description);
            skillRow.Show(icons.skill, Title(texts.skill, "E", data.Skill), texts.skill.description);
            ultimateRow.Show(icons.ultimate, Title(texts.ultimate, "R", data.Ultimate), texts.ultimate.description);
        }

        // The cooldown comes from the skill data, so it is always up to date
        private static string Title(SkillText text, string key, SkillData data) =>
            $"{text.title} [{key}] - {data.cooldown:0.#}s";
    }
}
