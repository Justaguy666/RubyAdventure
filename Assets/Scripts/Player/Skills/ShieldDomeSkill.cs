using Combat;
using Player.Party;
using UnityEngine;

namespace Player.Skills
{
    // Blocks all damage to the hero being played, as long as they stand inside the dome.
    // It also works after switching heroes.
    public class ShieldDomeSkill : SkillEffect
    {
        [Header("Shield")]
        [SerializeField] private float radius = 1.3f;

        private const float BlockTime = 0.1f; // Renewed every frame, so it ends right after leaving the dome

        protected override void OnPlay() => Protect();

        protected override void Update()
        {
            Protect();
            base.Update();
        }

        private void Protect()
        {
            Transform hero = PartyManager.ActiveHero;
            if (hero == null || Vector2.Distance(hero.position, transform.position) > radius) return;

            hero.GetComponent<HealthComponent>().BlockDamage(BlockTime);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
