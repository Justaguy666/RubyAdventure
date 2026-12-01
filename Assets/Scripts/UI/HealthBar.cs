using Combat;
using Player.Party;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private HealthComponent health;
        [SerializeField] private Image fill;
        [SerializeField] private Image trail;
        [SerializeField] private float trailSpeed = 1.5f;
        [SerializeField] private bool hideOnFullHealth = false;

        private CanvasGroup group;

        private void Awake()
        {
            if (health == null) health = GetComponentInParent<HealthComponent>();
            group = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Start()
        {
            if (health == null) return;
            Refresh(health.CurrentHealth, health.MaxHealth);
            if (trail != null) trail.fillAmount = fill.fillAmount;
        }

        private void Update()
        {
            if (trail == null) return;
            
            if (trail.fillAmount > fill.fillAmount)
            {
                trail.fillAmount = Mathf.MoveTowards(
                    trail.fillAmount,
                    fill.fillAmount,
                    trailSpeed * Time.deltaTime
                );
            }
            else
            {
                trail.fillAmount = fill.fillAmount;
            }
        }

        private void Subscribe()
        {
            if (health == null) return;
            health.OnHealthChanged += Refresh;
            health.OnDied += HandleDied;
        }

        private void Unsubscribe()
        {
            if (health == null) return;
            health.OnHealthChanged -= Refresh;
            health.OnDied -= HandleDied;
        }

        private void Refresh(int current, int max)
        {
            fill.fillAmount = max > 0 ? (float)current / max : 0f;
            if (hideOnFullHealth) group.alpha = current < max ? 1f : 0f;
        }

        private void HandleDied()
        {
            if (hideOnFullHealth) gameObject.SetActive(false);
        }

        public void SetTarget(HealthComponent newHealth)
        {
            Unsubscribe();
            health = newHealth;
            if (health == null) return;
            if (isActiveAndEnabled) Subscribe();

            Refresh(health.CurrentHealth, health.MaxHealth);
            if (trail != null) trail.fillAmount = fill.fillAmount;
        }
    }
}
