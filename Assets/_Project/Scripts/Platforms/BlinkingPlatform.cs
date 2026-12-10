using System.Collections;
using UnityEngine;

namespace NekoAscend.Platforms
{
    /// <summary>
    /// Plataforma que aparece y desaparece en ciclo.
    /// </summary>
    public class BlinkingPlatform : MonoBehaviour
    {
        [SerializeField] private float visibleTime = 2f;
        [SerializeField] private float hiddenTime = 2f;
        [SerializeField] private float warningTime = 0.5f;
        [SerializeField] private float startOffset = 0f;

        private Collider2D col;
        private SpriteRenderer sr;

        private void Awake()
        {
            col = GetComponent<Collider2D>();
            sr = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            StartCoroutine(BlinkRoutine());
        }

        private IEnumerator BlinkRoutine()
        {
            if (startOffset > 0f)
            {
                yield return new WaitForSeconds(startOffset);
            }

            while (true)
            {
                // Visible
                SetState(true, 1f);
                yield return new WaitForSeconds(Mathf.Max(0f, visibleTime - warningTime));

                // Aviso (parpadeo)
                float elapsed = 0f;
                while (elapsed < warningTime)
                {
                    elapsed += 0.1f;
                    if (sr != null) sr.enabled = !sr.enabled;
                    yield return new WaitForSeconds(0.1f);
                }

                // Oculta
                SetState(false, 0f);
                yield return new WaitForSeconds(hiddenTime);
            }
        }

        private void SetState(bool enabled, float alpha)
        {
            if (col != null) col.enabled = enabled;
            if (sr != null)
            {
                sr.enabled = true;
                Color c = sr.color;
                c.a = enabled ? 1f : 0.15f;
                sr.color = c;
            }
        }
    }
}
