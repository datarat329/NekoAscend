using UnityEngine;

namespace NekoAscend.Player
{
    /// <summary>
    /// Detecta suelo, paredes y techo usando checks fisicos.
    /// Si no hay transforms asignados, calcula posiciones desde el collider.
    /// </summary>
    public class PlayerCollisionSensors : MonoBehaviour
    {
        [Header("Referencias (opcionales)")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private Transform wallCheckLeft;
        [SerializeField] private Transform wallCheckRight;
        [SerializeField] private Transform ceilingCheck;
        [SerializeField] private CapsuleCollider2D bodyCollider;

        [Header("Configuracion")]
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.55f, 0.1f);
        [SerializeField] private Vector2 wallCheckSize = new Vector2(0.12f, 0.7f);
        [SerializeField] private Vector2 ceilingCheckSize = new Vector2(0.45f, 0.1f);
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask clingWallLayer;

        public bool IsGrounded { get; private set; }
        public bool IsTouchingWallLeft { get; private set; }
        public bool IsTouchingWallRight { get; private set; }
        public bool IsTouchingClingWallLeft { get; private set; }
        public bool IsTouchingClingWallRight { get; private set; }
        public bool CeilingAbove { get; private set; }

        public bool IsTouchingWallAny => IsTouchingWallLeft || IsTouchingWallRight;
        public bool IsTouchingClingWall => IsTouchingClingWallLeft || IsTouchingClingWallRight;

        private void Awake()
        {
            if (bodyCollider == null)
            {
                bodyCollider = GetComponent<CapsuleCollider2D>();
            }
        }

        public void UpdateSensors()
        {
            Vector2 boundsCenter = bodyCollider != null ? (Vector2)bodyCollider.bounds.center : (Vector2)transform.position;
            Vector2 boundsExtents = bodyCollider != null ? (Vector2)bodyCollider.bounds.extents : new Vector2(0.35f, 0.55f);

            Vector2 groundPos = groundCheck != null ? (Vector2)groundCheck.position : new Vector2(boundsCenter.x, boundsCenter.y - boundsExtents.y);
            Vector2 leftPos = wallCheckLeft != null ? (Vector2)wallCheckLeft.position : new Vector2(boundsCenter.x - boundsExtents.x, boundsCenter.y);
            Vector2 rightPos = wallCheckRight != null ? (Vector2)wallCheckRight.position : new Vector2(boundsCenter.x + boundsExtents.x, boundsCenter.y);
            Vector2 ceilPos = ceilingCheck != null ? (Vector2)ceilingCheck.position : new Vector2(boundsCenter.x, boundsCenter.y + boundsExtents.y);

            IsGrounded = Physics2D.OverlapBox(groundPos, groundCheckSize, 0f, groundLayer);

            IsTouchingWallLeft = Physics2D.OverlapBox(leftPos, wallCheckSize, 0f, groundLayer);
            IsTouchingWallRight = Physics2D.OverlapBox(rightPos, wallCheckSize, 0f, groundLayer);
            IsTouchingClingWallLeft = Physics2D.OverlapBox(leftPos, wallCheckSize, 0f, clingWallLayer);
            IsTouchingClingWallRight = Physics2D.OverlapBox(rightPos, wallCheckSize, 0f, clingWallLayer);

            CeilingAbove = Physics2D.OverlapBox(ceilPos, ceilingCheckSize, 0f, groundLayer);
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 boundsCenter = bodyCollider != null ? (Vector2)bodyCollider.bounds.center : (Vector2)transform.position;
            Vector2 boundsExtents = bodyCollider != null ? (Vector2)bodyCollider.bounds.extents : new Vector2(0.35f, 0.55f);

            Vector2 groundPos = groundCheck != null ? (Vector2)groundCheck.position : new Vector2(boundsCenter.x, boundsCenter.y - boundsExtents.y);
            Vector2 leftPos = wallCheckLeft != null ? (Vector2)wallCheckLeft.position : new Vector2(boundsCenter.x - boundsExtents.x, boundsCenter.y);
            Vector2 rightPos = wallCheckRight != null ? (Vector2)wallCheckRight.position : new Vector2(boundsCenter.x + boundsExtents.x, boundsCenter.y);
            Vector2 ceilPos = ceilingCheck != null ? (Vector2)ceilingCheck.position : new Vector2(boundsCenter.x, boundsCenter.y + boundsExtents.y);

            DrawBox(groundPos, groundCheckSize, IsGrounded ? Color.green : Color.red);
            DrawBox(leftPos, wallCheckSize, (IsTouchingWallLeft || IsTouchingClingWallLeft) ? Color.cyan : Color.yellow);
            DrawBox(rightPos, wallCheckSize, (IsTouchingWallRight || IsTouchingClingWallRight) ? Color.cyan : Color.yellow);
            DrawBox(ceilPos, ceilingCheckSize, CeilingAbove ? Color.magenta : Color.gray);
        }

        private static void DrawBox(Vector2 position, Vector2 size, Color color)
        {
            Gizmos.color = color;
            Gizmos.DrawWireCube(position, size);
        }
    }
}
