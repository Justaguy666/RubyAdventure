using Combat;
using Player.Party;
using Player.Skills;
using System.Collections.Generic;
using UnityEngine;

namespace UI.HUD
{
    // Shows the whole party: slot i is the hero on key i + 1.
    public class PartyHUD : MonoBehaviour
    {
        [SerializeField] private PartySlot[] slots;

        private readonly List<HealthComponent> healths = new List<HealthComponent>();
        private readonly List<PlayerSkill> skills = new List<PlayerSkill>();

        private void OnEnable() => PartyManager.OnHeroSwitched += HandleHeroSwitched;
        private void OnDisable() => PartyManager.OnHeroSwitched -= HandleHeroSwitched;

        // PartyManager fills Heroes in Awake, so it is always ready in Start
        private void Start()
        {
            IReadOnlyList<GameObject> heroes = PartyManager.Heroes;
            int heroCount = heroes != null ? heroes.Count : 0;

            for (int i = 0; i < slots.Length; ++i)
            {
                bool hasHero = i < heroCount;
                slots[i].gameObject.SetActive(hasHero); // Hide the slots with no hero
                if (!hasHero) continue;

                HeroInfo info = heroes[i].GetComponent<HeroInfo>();
                slots[i].Setup(info != null ? info.Portrait : null, i + 1);

                HealthComponent health = heroes[i].GetComponent<HealthComponent>();
                health.OnDied += Refresh;
                healths.Add(health);
                skills.Add(heroes[i].GetComponent<PlayerSkill>());
            }
            Refresh();
        }

        private void OnDestroy()
        {
            foreach (HealthComponent health in healths)
            {
                if (health != null) health.OnDied -= Refresh;
            }
        }

        // Cooldowns also run for the heroes that are not being played, so check all of them
        private void Update()
        {
            for (int i = 0; i < skills.Count; ++i)
                slots[i].SetUltimateReady(!healths[i].IsDead && skills[i].IsReady(SkillType.Ultimate));
        }

        private void HandleHeroSwitched(GameObject _) => Refresh();

        private void Refresh()
        {
            for (int i = 0; i < healths.Count; ++i)
            {
                bool isActive = healths[i].transform == PartyManager.ActiveHero;
                slots[i].SetState(isActive, healths[i].IsDead);
            }
        }
    }
}
