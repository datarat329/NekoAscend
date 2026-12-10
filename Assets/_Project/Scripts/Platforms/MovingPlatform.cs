using UnityEngine;
using System.Collections.Generic;

namespace NekoAscend.Platforms
{
    /// <summary>
    /// Plataforma movil entre puntos. Transporta al jugador sin deslizarlo.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [Header("Ruta")]
        [SerializeField] private Transform[] points;
        [SerializeField] private float speed = 2f;
        [SerializeField] private float waitTime = 0.2f;
        [SerializeField] private bool loop = true;

        [Header("Transporte")]
        [SerializeField] private string playerTag = "Player";

        private Rigidbody2D rb;
        private int currentIndex;
        private int direction = 1;
        private float waitTimer;
        private Vector2 lastPosition;
        private Vector2 delta;
        private readonly List<Rigidbody2D> riders = new List<Rigidbody2D>();

        public Vector2 Delta => delta;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            lastPosition = rb.position;
        }

        private void FixedUpdate()
        {
            MovePlatform();
            MoveRiders();
        }

        private void MovePlatform()
        {
            if (points == null || points.Length < 2)
            {
                delta = Vector2.zero;
                return;
            }

            if (waitTimer > 0f)
            {
                waitTimer -= Time.fixedDeltaTime;
                delta = Vector2.zero;
                lastPosition = rb.position;
                return;
            }

            Vector2 target = points[currentIndex].position;
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            delta = newPos - lastPosition;
            lastPosition = newPos;

            if (Vector2.Distance(newPos, target) < 0.01f)
            {
                waitTimer = waitTime;
                AdvanceIndex();
            }
        }

        private void AdvanceIndex()
        {
            int next = currentIndex + direction;
            if (next >= points.Length || next < 0)
            {
                if (loop)
                {
                    next = 0;
                    direction = 1;
                }
                else
                {
                    direction *= -1;
                    next = currentIndex + direction;
                }
            }
            currentIndex = Mathf.Clamp(next, 0, points.Length - 1);
        }

        private void MoveRiders()
        {
            if (delta == Vector2.zero) return;

            for (int i = riders.Count - 1; i >= 0; i--)
            {
                Rigidbody2D rider = riders[i];
                if (rider == null)
                {
                    riders.RemoveAt(i);
                    continue;
                }

                // Mover al rider con la plataforma (mantiene velocidad propia)
                rider.position += delta;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag(playerTag)) return;
            if (!IsStandingOnTop(collision)) return;

            Rigidbody2D riderRb = collision.collider.attachedRigidbody;
            if (riderRb != null && !riders.Contains(riderRb))
            {
                riders.Add(riderRb);
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag(playerTag)) return;
            Rigidbody2D riderRb = collision.collider.attachedRigidbody;
            if (riderRb != null)
            {
                riders.Remove(riderRb);
            }
        }

        private bool IsStandingOnTop(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Normal apunta hacia afuera de la plataforma; si el jugador esta encima, la normal apunta hacia arriba.
                if (contact.normal.y > 0.5f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
