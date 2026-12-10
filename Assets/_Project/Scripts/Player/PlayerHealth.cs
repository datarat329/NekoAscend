using UnityEngine;
using System.Collections;

namespace NekoAscend.Player
{
    /// <summary>
    /// Maneja muerte, invencibilidad y reaparicion de Nova.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Estado")]
        [SerializeField] private bool isDead;
        [SerializeField] private bool isInvincible;

        [Header("Invencibilidad")]
        [SerializeField] private float invincibilityDuration = 1.5f;
        [SerializeField] private float blinkInterval = 0.08f;

        [Header("Referencias")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAnimatorBridge animatorBridge;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Animator animator;

        private Coroutine invincibleRoutine;

        public bool IsDead => isDead;
        public bool IsInvincible => isInvincible;

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (movement == null) movement = GetComponent<PlayerMovement>();
            if (animatorBridge == null) animatorBridge = GetComponent<PlayerAnimatorBridge>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponent<Animator>();
        }

        public void Die()
        {
            if (isDead || isInvincible) return;

            isDead = true;
            if (movement != null) movement.enabled = false;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.simulated = false;
            }

            if (animatorBridge != null) animatorBridge.TriggerDie();

            if (Common.GameManager.Instance != null)
            {
                Common.GameManager.Instance.HandlePlayerDeath();
            }
            else
            {
                // Fallback: revive en el lugar si no hay GameManager
                Revive();
            }
        }

        public void Revive()
        {
            isDead = false;
            if (body != null)
            {
                body.simulated = true;
                body.linearVelocity = Vector2.zero;
            }

            if (movement != null)
            {
                movement.ResetMovementState();
                movement.enabled = true;
            }

            // Reset visual/animacion para que no quede "acostado"
            if (animator != null)
            {
                animator.Rebind();
                animator.Update(0f);
                animator.Play("Idle", 0, 0f);
            }

            StartInvincibility(invincibilityDuration);
        }

        public void StartInvincibility(float duration)
        {
            if (invincibleRoutine != null) StopCoroutine(invincibleRoutine);
            invincibleRoutine = StartCoroutine(InvincibilityRoutine(duration));
        }

        private IEnumerator InvincibilityRoutine(float duration)
        {
            isInvincible = true;
            float elapsed = 0f;
            bool visible = true;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                visible = !visible;
                if (spriteRenderer != null)
                {
                    Color c = spriteRenderer.color;
                    c.a = visible ? 0.4f : 1f;
                    spriteRenderer.color = c;
                }
                yield return new WaitForSeconds(blinkInterval);
            }

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = 1f;
                spriteRenderer.color = c;
            }

            isInvincible = false;
            invincibleRoutine = null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var hazard = other.GetComponent<Common.Hazard>();
            if (hazard != null && hazard.InstantKill)
            {
                Die();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var hazard = collision.collider.GetComponent<Common.Hazard>();
            if (hazard != null && hazard.InstantKill)
            {
                Die();
            }
        }
    }
}
