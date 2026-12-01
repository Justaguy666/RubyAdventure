using Combat;
using UnityEngine;

namespace Items
{
    // May leave an item behind when this object dies
    [RequireComponent(typeof(HealthComponent))]
    public class LootDrop : MonoBehaviour
    {
        [SerializeField] private GameObject itemPrefab;
        [SerializeField, Range(0f, 1f)] private float dropChance = 0.25f;

        private HealthComponent health;

        private void Awake() => health = GetComponent<HealthComponent>();
        private void OnEnable() => health.OnDied += TryDrop;
        private void OnDisable() => health.OnDied -= TryDrop;

        private void TryDrop()
        {
            if (itemPrefab == null || Random.value >= dropChance) return;
            Instantiate(itemPrefab, transform.position, Quaternion.identity);
        }
    }
}
