using Combat;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemies.Spawners
{
    [RequireComponent(typeof(Animator), typeof(HealthComponent))]
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private float spawnInterval = 5f;
        [SerializeField] private int maxAlive = 3;
        [SerializeField] private float spawnDelay = 1f;

        [Header("Position")]
        [SerializeField] private float spawnRadius = 1.2f;
        [SerializeField] private float minDistance = 0.6f;
        [SerializeField] private float checkRadius = 0.3f;
        [SerializeField] private LayerMask blockingLayers;
        [SerializeField] private int maxAttempts = 10;

        private HealthComponent health;
        private Animator anim;
        private int aliveCount;

        private static readonly int SpawnHash = Animator.StringToHash("Spawn");

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            anim = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            health.OnDied += HandleDied;
            StartCoroutine(SpawnLoop());
        }

        private void OnDisable()
        {
            health.OnDied -= HandleDied;
        }

        private IEnumerator SpawnLoop()
        {
            yield return new WaitForSeconds(spawnDelay);
            var wait = new WaitForSeconds(spawnInterval);

            while (!health.IsDead)
            {
                if (aliveCount < maxAlive) TrySpawn();
                yield return wait;
            }
        }

        private void TrySpawn()
        {
            for (int i = 0; i < maxAttempts; ++i)
            {
                Vector2 dir = Random.insideUnitCircle.normalized;
                float dist = Random.Range(minDistance, spawnRadius);
                Vector2 pos = (Vector2)transform.position + dir * dist;

                if (Physics2D.OverlapCircle(pos, checkRadius, blockingLayers))
                    continue;

                Spawn(pos);
                return;
            }
        }

        private void Spawn(Vector2 pos)
        {
            GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
            anim.SetTrigger(SpawnHash);
            ++aliveCount;

            if (enemy.TryGetComponent(out HealthComponent health))
            {
                health.OnDied += () => --aliveCount;
            }
        }

        private void HandleDied()
        {
            StopAllCoroutines();
        }
    }
}
