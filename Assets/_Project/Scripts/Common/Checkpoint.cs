using UnityEngine;

namespace NekoAscend.Common
{
    /// <summary>
    /// Punto de reaparicion. Se activa al tocarlo el jugador.
    /// </summary>
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private bool isActivated;
        [SerializeField] private string playerTag = "Player";

        public bool IsActivated => isActivated;
        public Vector3 RespawnPosition => respawnPoint != null ? respawnPoint.position : transform.position;

        private void Awake()
        {
            if (respawnPoint == null)
            {
                respawnPoint = transform;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isActivated) return;
            if (!other.CompareTag(playerTag)) return;

            isActivated = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetCheckpoint(this);
            }

            // Feedback visual simple
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.green;
            }
        }
    }
}
