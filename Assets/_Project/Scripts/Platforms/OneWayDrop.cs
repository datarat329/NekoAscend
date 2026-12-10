using System.Collections;
using UnityEngine;

namespace NekoAscend.Platforms
{
    /// <summary>
    /// Permite bajar de una plataforma one-way con Agacharse + Salto.
    /// Requiere PlatformEffector2D en el mismo objeto.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class OneWayDrop : MonoBehaviour
    {
        [SerializeField] private float dropDisableTime = 0.35f;
        [SerializeField] private string playerTag = "Player";

        private Collider2D platformCollider;
        private Coroutine routine;

        private void Awake()
        {
            platformCollider = GetComponent<Collider2D>();
        }

        public void RequestDrop(Collider2D playerCollider)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(DropRoutine(playerCollider));
        }

        private IEnumerator DropRoutine(Collider2D playerCollider)
        {
            if (playerCollider != null && platformCollider != null)
            {
                Physics2D.IgnoreCollision(playerCollider, platformCollider, true);
                yield return new WaitForSeconds(dropDisableTime);
                if (playerCollider != null && platformCollider != null)
                {
                    Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
                }
            }
            routine = null;
        }
    }
}
