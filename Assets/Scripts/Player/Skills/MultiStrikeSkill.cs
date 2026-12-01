using Combat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player.Skills
{
    // Drops one effect on each of the nearest enemies, one after another
    public class MultiStrikeSkill : SkillEffect
    {
        [Header("Strikes")]
        [SerializeField] private SkillEffect strikePrefab;
        [SerializeField] private float range = 8f;
        [SerializeField] private int maxTargets = 6;
        [SerializeField] private float strikeInterval = 0.12f; // Duration must be longer than maxTargets * strikeInterval
        [SerializeField] private LayerMask targetLayers;

        protected override void OnPlay() => StartCoroutine(StrikeRoutine(FindTargets()));

        private List<Transform> FindTargets()
        {
            Vector2 origin = transform.position;
            var targets = new List<Transform>();

            foreach (Collider2D hit in Physics2D.OverlapCircleAll(origin, range, targetLayers))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null && !target.IsDead) targets.Add(hit.transform);
            }

            // Nearest first, then keep only the first maxTargets
            targets.Sort((a, b) => Vector2.Distance(origin, a.position).CompareTo(Vector2.Distance(origin, b.position)));
            if (targets.Count > maxTargets) targets.RemoveRange(maxTargets, targets.Count - maxTargets);
            return targets;
        }

        private IEnumerator StrikeRoutine(List<Transform> targets)
        {
            foreach (Transform target in targets)
            {
                if (target == null) continue; // Destroyed while waiting

                SkillEffect strike = Instantiate(strikePrefab, target.position, Quaternion.identity);
                strike.Follow(target);
                strike.Play(Caster);
                yield return new WaitForSeconds(strikeInterval);
            }
        }
    }
}
