using System.Collections;
using UnityEngine;

namespace NekoAscend.Common
{
    /// <summary>
    /// Controla estado del nivel, checkpoint activo y reaparicion.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Referencias")]
        [SerializeField] private Transform player;
        [SerializeField] private Player.PlayerHealth playerHealth;
        [SerializeField] private Rigidbody2D playerRb;

        [Header("Respawn")]
        [SerializeField] private float respawnDelay = 0.25f;
        [SerializeField] private Vector3 defaultSpawnPosition;

        private Checkpoint currentCheckpoint;
        private bool isRespawning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) player = p.transform;
            }

            if (player != null)
            {
                if (playerHealth == null) playerHealth = player.GetComponent<Player.PlayerHealth>();
                if (playerRb == null) playerRb = player.GetComponent<Rigidbody2D>();
                defaultSpawnPosition = player.position;
            }
        }

        public void SetCheckpoint(Checkpoint checkpoint)
        {
            currentCheckpoint = checkpoint;
            Debug.Log("[GameManager] Checkpoint activado: " + checkpoint.name);
        }

        public void HandlePlayerDeath()
        {
            if (isRespawning) return;
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            isRespawning = true;

            // pequena pausa para feedback
            yield return new WaitForSeconds(respawnDelay);

            Vector3 spawnPos = currentCheckpoint != null ? currentCheckpoint.RespawnPosition : defaultSpawnPosition;
            if (player != null)
            {
                if (playerRb != null)
                {
                    playerRb.linearVelocity = Vector2.zero;
                }
                player.position = spawnPos;
            }

            if (playerHealth != null)
            {
                playerHealth.Revive();
            }

            isRespawning = false;
        }
    }
}
