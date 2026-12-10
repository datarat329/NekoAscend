using System.Collections;
using UnityEngine;

namespace NekoAscend.Platforms
{
    /// <summary>
    /// Plataforma que tiembla, desaparece y reaparece.
    /// </summary>
    public class CrumblingPlatform : MonoBehaviour
    {
        [SerializeField] private float shakeDuration = 0.5f;
        [SerializeField] private float respawnDelay = 3f;
        [SerializeField] private float shakeAmount = 0.05f;
        [SerializeField] private string playerTag = "Player";

        private Vector3 originalPos;
        private Collider2D col;
        private SpriteRenderer sr;
        private bool isBreaking;

        private void Awake()
        {
            originalPos = transform.localPosition;
            col = GetComponent<Collider2D>();
            sr = GetComponent<SpriteRenderer>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (isBreaking) return;
            if (!collision.collider.CompareTag(playerTag)) return;
            if (!IsStandingOnTop(collision)) return;
            TryStartBreak(collision);
            StartCoroutine(BreakRoutine());
        }

        private IEnumerator BreakRoutine()
        {
            isBreaking = true;
            float elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-shakeAmount, shakeAmount);
                transform.localPosition = originalPos + new Vector3(x, 0f, 0f);
                yield return null;
            }

            transform.localPosition = originalPos;
            SetEnabled(false);

            yield return new WaitForSeconds(respawnDelay);

            SetEnabled(true);
            isBreaking = false;
        }

        private void SetEnabled(bool value)
        {
            if (col != null) col.enabled = value;
            if (sr != null) sr.enabled = value;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryStartBreak(collision);
        }

        private void TryStartBreak(Collision2D collision)
        {
            if (isBreaking) return;
            if (!collision.collider.CompareTag(playerTag)) return;
            if (!IsStandingOnTop(collision)) return;

            StartCoroutine(BreakRoutine());
        }

        private bool IsStandingOnTop(Collision2D collision)
        {
            // Parte superior real del collider de la plataforma (con un pequeño margen de tolerancia)
            float topThreshold = col.bounds.max.y - 0.05f;

            foreach (ContactPoint2D contact in collision.contacts)
            {
                bool normalPointingUp = contact.normal.y > 0.3f;
                bool contactNearTop = contact.point.y >= topThreshold;
                bool playerAbovePlatform = collision.transform.position.y > transform.position.y;

                if (normalPointingUp && contactNearTop && playerAbovePlatform)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
