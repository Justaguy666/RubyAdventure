using Combat;
using Player.Skills;
using System;
using UnityEngine;

namespace Data
{
    // Combat numbers of one hero. One asset per hero, so all heroes share the same PlayerAttack script.
    [CreateAssetMenu(menuName = "RubyAdventure/Hero Combat Data", fileName = "CombatData_Hero")]
    public class HeroCombatData : ScriptableObject
    {
        [Tooltip("One element per combo hit. Element 0 plays the Attack state, element 1 plays Attack2, ...")]
        [SerializeField] private AttackStepData[] comboSteps = { new AttackStepData() };

        [SerializeField] private SkillData charge;
        [SerializeField] private SkillData skill;
        [SerializeField] private SkillData ultimate;
        [SerializeField] private HeroIcons icons;
        [SerializeField] private HeroTexts texts;

        public SkillData Charge => charge;
        public SkillData Skill => skill;
        public SkillData Ultimate => ultimate;
        public HeroIcons Icons => icons;
        public HeroTexts Texts => texts;
        public int ComboCount => comboSteps.Length;
        public AttackStepData GetStep(int index) => comboSteps[index];
    }

    [Serializable]
    public class SkillData
    {
        public SkillEffect effectPrefab;
        public AudioClip castSound;
        public float cooldown = 8f;

        [Tooltip("On: the effect appears on the hero. Off: on the nearest enemy within castRange.")]
        public bool castOnSelf;

        [Tooltip("How far the hero looks for enemies.")]
        public float castRange;

        [Tooltip("Can't be cast when no enemy is within castRange.")]
        public bool requiresTarget;

        [Tooltip("Seconds without taking damage from the start of the cast, so it can't be interrupted. 0 = none.")]
        public float castProtection;

        [Tooltip("Distance in front of the hero when no enemy is in range.")]
        public float noTargetDistance = 2.5f;
    }

    // Icons of the skill bar
    [Serializable]
    public class HeroIcons
    {
        public Sprite basic;
        public Sprite charge;
        public Sprite skill;
        public Sprite ultimate;
    }

    // Texts of the skill info panel. Numbers inside the descriptions are typed by hand
    [Serializable]
    public class HeroTexts
    {
        public string heroName;
        public SkillText basic;
        public SkillText charge;
        public SkillText skill;
        public SkillText ultimate;
    }

    [Serializable]
    public class SkillText
    {
        public string title;
        [TextArea] public string description;
    }

    [Serializable]
    public class AttackStepData
    {
        public int damage = 1;
        public float range = 0.4f;   // Distance from the hero's body to the hit circle
        public float radius = 0.35f; // Size of the hit circle

        [Tooltip("Optional. Replaces the hero's default projectile for this hit. Range and radius are not used for projectiles.")]
        public Projectile projectileOverride;
    }
}
