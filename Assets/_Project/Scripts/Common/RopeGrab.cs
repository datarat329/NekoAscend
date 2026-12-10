using UnityEngine;
using UnityEngine.InputSystem;
using NekoAscend.Player;

namespace NekoAscend.Common
{
    /// <summary>
    /// Permite a Nova agarrarse a una cuerda y soltarse saltando.
    /// </summary>
    public class RopeGrab : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D playerRb;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private float attachCooldown = 0.2f;

        private HingeJoint2D joint;
        private RopeSegment currentRope;
        private float cooldownTimer;

        private void Awake()
        {
            if (playerRb == null) playerRb = GetComponent<Rigidbody2D>();
            if (input == null) input = GetComponent<PlayerInputReader>();
            if (movement == null) movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

            if (joint != null)
            {
                // Soltar con salto
                if (input != null && input.JumpPressed)
                {
                    Detach(true);
                }
                return;
            }

            // Agarrar con W/arriba cerca de cuerda
            if (currentRope != null && cooldownTimer <= 0f && input != null && input.Move.y > 0.5f)
            {
                Attach(currentRope);
            }
        }

        private void Attach(RopeSegment rope)
        {
            if (rope == null || rope.Rigidbody2D == null) return;
            joint = gameObject.AddComponent<HingeJoint2D>();
            joint.connectedBody = rope.Rigidbody2D;
            joint.autoConfigureConnectedAnchor = true;
            joint.enableCollision = false;
            if (movement != null) movement.enabled = false;
        }

        private void Detach(bool giveJump)
        {
            if (joint != null)
            {
                Destroy(joint);
                joint = null;
            }
            if (movement != null) movement.enabled = true;

            if (giveJump && playerRb != null)
            {
                // conservar impulso y dar un pequeno salto
                Vector2 v = playerRb.linearVelocity;
                v.y = Mathf.Max(v.y, 10f);
                playerRb.linearVelocity = v;
            }

            cooldownTimer = attachCooldown;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rope = other.GetComponent<RopeSegment>();
            if (rope != null) currentRope = rope;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var rope = other.GetComponent<RopeSegment>();
            if (rope != null && currentRope == rope)
            {
                if (joint == null) currentRope = null;
            }
        }
    }
}
