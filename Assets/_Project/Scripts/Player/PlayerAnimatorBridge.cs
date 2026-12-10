using UnityEngine;

namespace NekoAscend.Player
{
    /// <summary>
    /// Envia parametros de movimiento al Animator de Nova.
    /// </summary>
    public class PlayerAnimatorBridge : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private PlayerCollisionSensors sensors;

        [Header("Nombres de parametros")]
        [SerializeField] private string speedParam = "Speed";
        [SerializeField] private string yVelocityParam = "YVelocity";
        [SerializeField] private string groundedParam = "Grounded";
        [SerializeField] private string crouchingParam = "Crouching";
        [SerializeField] private string sprintingParam = "Sprinting";
        [SerializeField] private string wallSlidingParam = "WallSliding";
        [SerializeField] private string wallClingingParam = "WallClinging";

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (movement == null) movement = GetComponent<PlayerMovement>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (sensors == null) sensors = GetComponent<PlayerCollisionSensors>();
        }

        private void Update()
        {
            if (animator == null || movement == null || body == null)
            {
                return;
            }

            float speed = Mathf.Abs(body.linearVelocity.x);
            float yVel = body.linearVelocity.y;
            bool grounded = sensors != null ? sensors.IsGrounded : false;
            var state = movement.CurrentState;

            animator.SetFloat(speedParam, speed);
            animator.SetFloat(yVelocityParam, yVel);
            animator.SetBool(groundedParam, grounded);
            animator.SetBool(crouchingParam, state == PlayerMovement.MovementState.Crouch || state == PlayerMovement.MovementState.Slide);
            animator.SetBool(sprintingParam, state == PlayerMovement.MovementState.Sprint);
            animator.SetBool(wallSlidingParam, state == PlayerMovement.MovementState.WallSlide);
            animator.SetBool(wallClingingParam, state == PlayerMovement.MovementState.WallCling);
        }

        public void TriggerJump() => SetTriggerSafe("Jump");
        public void TriggerDoubleJump() => SetTriggerSafe("DoubleJump");
        public void TriggerWallJump() => SetTriggerSafe("WallJump");
        public void TriggerHurt() => SetTriggerSafe("Hurt");
        public void TriggerDie() => SetTriggerSafe("Die");

        private void SetTriggerSafe(string triggerName)
        {
            if (animator == null) return;
            animator.SetTrigger(triggerName);
        }
    }
}
