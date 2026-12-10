using UnityEngine;

namespace NekoAscend.Common
{
    /// <summary>
    /// Puerta simple que se abre/desactiva al recibir activacion.
    /// </summary>
    public class Door : MonoBehaviour
    {
        [SerializeField] private bool isOpen;
        [SerializeField] private Collider2D doorCollider;
        [SerializeField] private SpriteRenderer doorRenderer;

        private void Awake()
        {
            if (doorCollider == null) doorCollider = GetComponent<Collider2D>();
            if (doorRenderer == null) doorRenderer = GetComponent<SpriteRenderer>();
            ApplyState();
        }

        public void Open()
        {
            isOpen = true;
            ApplyState();
        }

        public void Close()
        {
            isOpen = false;
            ApplyState();
        }

        private void ApplyState()
        {
            if (doorCollider != null) doorCollider.enabled = !isOpen;
            if (doorRenderer != null)
            {
                Color c = doorRenderer.color;
                c.a = isOpen ? 0.2f : 1f;
                doorRenderer.color = c;
            }
        }
    }
}
