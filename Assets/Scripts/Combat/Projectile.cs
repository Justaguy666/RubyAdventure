using System;
using System.Collections;
using UnityEngine;

namespace Combat
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 6f;
        [SerializeField] private float lifetime = 1.5f;
        [SerializeField] private LayerMask hitLayers;
        [SerializeField] private LayerMask blockLayers;
        [SerializeField] private GameObject hitVfx;

        [Header("Visual")]
        [SerializeField] private Transform visual; // Child with the sprite
        [SerializeField] private float visualHeight = 0.2f; // The collider flies at foot level, the sprite is drawn higher

        private Rigidbody2D rb;
        private int damage;
        private Vector2 direction;
        private bool hasHit; // Destroy waits until the end of the frame, so block a second hit

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void Launch(Vector2 dir, int dmg)
        {
            direction = dir.normalized;
            damage = dmg;
            rb.linearVelocity = direction * speed;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            // World position: the sprite is always raised upwards, whatever the rotation
            if (visual != null) visual.position = transform.position + Vector3.up * visualHeight;

            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;

            int layerBit = 1 << other.gameObject.layer;

            if ((hitLayers.value & layerBit) != 0) // Hit something that can take damage
            {
                IDamageable target = other.GetComponentInParent<IDamageable>();

                if (target == null || target.IsDead) return;

                target.TakeDamage(damage, direction);
                Hit();
            }
            else if ((blockLayers.value & layerBit) != 0) // Hit something that blocks the projectile
            {
                Hit();
            }
        }

        private void Hit()
        {
            hasHit = true;

            if (hitVfx != null)
            {
                Instantiate(hitVfx, visual != null ? visual.position : transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}