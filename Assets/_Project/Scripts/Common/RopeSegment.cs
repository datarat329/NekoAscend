using UnityEngine;

namespace NekoAscend.Common
{
    /// <summary>
    /// Marca un segmento de cuerda como agarrable.
    /// </summary>
    public class RopeSegment : MonoBehaviour
    {
        public Rigidbody2D Rigidbody2D { get; private set; }

        private void Awake()
        {
            Rigidbody2D = GetComponent<Rigidbody2D>();
        }
    }
}
