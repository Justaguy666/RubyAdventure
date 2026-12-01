using Player.Combat;
using UnityEngine;

namespace Player.Skills
{
    // Raises the caster's attack damage while the effect lasts. The aura follows the caster.
    public class DamageBuffSkill : SkillEffect
    {
        [Header("Buff")]
        [SerializeField] private float damageMultiplier = 2f;
        [SerializeField] private GameObject aura;

        protected override void OnPlay() =>
            Caster.GetComponent<PlayerAttack>().ApplyDamageBuff(damageMultiplier, Duration);

        private void LateUpdate()
        {
            if (Caster == null) return;

            transform.position = Caster.transform.position;
            aura.SetActive(Caster.activeInHierarchy); // Hidden while another hero is being played
        }
    }
}
