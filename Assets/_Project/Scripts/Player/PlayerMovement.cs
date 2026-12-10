using UnityEngine;
using NekoAscend.Environment;

namespace NekoAscend.Player
{
    /// <summary>
    /// Controla el movimiento de Nova (Hito 2 + Hito 3: paredes).
    /// Entrada en Update, fisica en FixedUpdate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerCollisionSensors))]
    public class PlayerMovement : MonoBehaviour
    {
        public enum MovementState
        {
            Idle,
            Run,
            Sprint,
            Crouch,
            Slide,
            Jump,
            Fall,
            WallSlide,
            WallCling,
            WallJump,
            Hurt,
            Dead
        }

        [Header("Referencias")]
        [SerializeField] private PlayerMovementConfig config;
        [SerializeField] private CapsuleCollider2D bodyCollider;
        [SerializeField] private PlayerAnimatorBridge animatorBridge;

        [Header("Debug")]
        [SerializeField] private MovementState currentState = MovementState.Idle;
        [SerializeField] private float clingStaminaCurrent;

        public MovementState CurrentState => currentState;
        public bool IsFacingRight => facingRight;
        public bool IsSliding => currentState == MovementState.Slide;
        public bool IsCrouching => currentState == MovementState.Crouch || currentState == MovementState.Slide;
        public float ClingStaminaCurrent => clingStaminaCurrent;
        public float ClingStaminaMax => config != null ? config.clingStaminaMax : 0f;
        public float ClingStaminaNormalized => (config != null && config.clingStaminaMax > 0f) ? clingStaminaCurrent / config.clingStaminaMax : 0f;

        public void ResetMovementState()
        {
            currentState = MovementState.Idle;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            wallCoyoteTimer = 0f;
            wallJumpControlLockTimer = 0f;
            slideTimer = 0f;
            slideCooldownTimer = 0f;
            if (config != null)
            {
                airJumpsRemaining = config.maxAirJumps;
                clingStaminaCurrent = config.clingStaminaMax;
            }

            // Restaurar collider si quedo agachado
            if (bodyCollider != null && colliderAdjustedForCrouch)
            {
                bodyCollider.size = originalColliderSize;
                bodyCollider.offset = originalColliderOffset;
                colliderAdjustedForCrouch = false;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = config != null ? config.gravityScale : 3f;
            }
        }

        private Rigidbody2D rb;
        private PlayerInputReader input;
        private PlayerCollisionSensors sensors;

        private float coyoteTimer;
        private float jumpBufferTimer;
        private float wallCoyoteTimer;
        private int airJumpsRemaining;
        private bool facingRight = true;

        private float slideTimer;
        private float slideCooldownTimer;
        private float slideDirection = 1f;

        private Vector2 originalColliderSize;
        private Vector2 originalColliderOffset;
        private bool colliderAdjustedForCrouch;

        private int wallDirection; // -1 = pared a la izquierda, 1 = pared a la derecha, 0 = ninguna
        private int lastWallDirection;
        private float wallJumpControlLockTimer;
        private bool wasTouchingWall;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            input = GetComponent<PlayerInputReader>();
            sensors = GetComponent<PlayerCollisionSensors>();

            if (bodyCollider == null)
            {
                bodyCollider = GetComponent<CapsuleCollider2D>();
            }

            if (bodyCollider != null)
            {
                originalColliderSize = bodyCollider.size;
                originalColliderOffset = bodyCollider.offset;
            }

            if (config != null)
            {
                rb.gravityScale = config.gravityScale;
                clingStaminaCurrent = config.clingStaminaMax;
            }
        }

        private void Update()
        {
            if (config == null)
            {
                return;
            }

            sensors.UpdateSensors();
            UpdateWallDirection();
            UpdateTimers();
            HandleJumpInput();
            UpdateFacingDirection();
            UpdateState();
        }

        private void FixedUpdate()
        {
            if (config == null)
            {
                return;
            }

            ApplyHorizontalMovement();
            ApplyWallBehaviors();
            ApplyGravityModifiers();
            ClampFallSpeed();
        }

        private void UpdateWallDirection()
        {
            wasTouchingWall = wallDirection != 0;

            if (sensors.IsTouchingWallRight || sensors.IsTouchingClingWallRight)
            {
                wallDirection = 1;
            }
            else if (sensors.IsTouchingWallLeft || sensors.IsTouchingClingWallLeft)
            {
                wallDirection = -1;
            }
            else
            {
                wallDirection = 0;
            }

            if (wallDirection != 0)
            {
                lastWallDirection = wallDirection;
                wallCoyoteTimer = config.wallCoyoteTime;

                if (config.wallTouchRefillsAirJumps)
                {
                    airJumpsRemaining = config.maxAirJumps;
                }
            }
        }

        private void UpdateTimers()
        {
            if (sensors.IsGrounded)
            {
                coyoteTimer = config.coyoteTime;
                airJumpsRemaining = config.maxAirJumps;
                RechargeClingStamina();
            }
            else
            {
                coyoteTimer -= Time.deltaTime;
            }

            if (wallDirection == 0)
            {
                wallCoyoteTimer -= Time.deltaTime;
            }

            if (input.JumpPressed)
            {
                jumpBufferTimer = config.jumpBufferTime;
                input.ConsumeJumpPressed();
            }
            else
            {
                jumpBufferTimer -= Time.deltaTime;
            }

            if (slideCooldownTimer > 0f)
            {
                slideCooldownTimer -= Time.deltaTime;
            }

            if (wallJumpControlLockTimer > 0f)
            {
                wallJumpControlLockTimer -= Time.deltaTime;
            }

            if (currentState == MovementState.Slide)
            {
                slideTimer -= Time.deltaTime;
            }
        }

        private void HandleJumpInput()
        {
            if (jumpBufferTimer <= 0f)
            {
                return;
            }

            // Wall jump (prioridad cuando no esta en suelo)
            bool canWallJump = !sensors.IsGrounded && (wallDirection != 0 || wallCoyoteTimer > 0f);
            if (canWallJump)
            {
                DoWallJump();
                return;
            }

            // Bajar de plataforma one-way: agacharse + salto en suelo
            if (sensors.IsGrounded && input.CrouchHeld)
            {
                NekoAscend.Platforms.OneWayDrop oneWay = GetOneWayPlatformBelow();
                if (oneWay != null)
                {
                    oneWay.RequestDrop(bodyCollider);
                    jumpBufferTimer = 0f;
                    input.ConsumeJumpPressed();
                    return;
                }
            }

            // Si esta agachado y hay techo, no saltar.
            if (IsCrouching && sensors.CeilingAbove)
            {
                return;
            }

            // Salto desde suelo (o coyote).
            if (coyoteTimer > 0f)
            {
                DoJump(false);
                return;
            }

            // Doble salto en aire.
            if (!sensors.IsGrounded && airJumpsRemaining > 0)
            {
                airJumpsRemaining--;
                DoJump(true);
            }
        }

        private void DoJump(bool isDoubleJump)
        {
            if (IsCrouching)
            {
                if (sensors.CeilingAbove)
                {
                    return;
                }

                ExitCrouchOrSlide();
            }

            Vector2 velocity = rb.linearVelocity;
            velocity.y = config.jumpVelocity;
            rb.linearVelocity = velocity;

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            input.ConsumeJumpPressed();

            if (animatorBridge != null)
            {
                if (isDoubleJump) animatorBridge.TriggerDoubleJump();
                else animatorBridge.TriggerJump();
            }
        }

        private void DoWallJump()
        {
            if (IsCrouching)
            {
                ExitCrouchOrSlide();
            }

            int jumpDir = wallDirection != 0 ? -wallDirection : -lastWallDirection;
            if (jumpDir == 0)
            {
                jumpDir = facingRight ? -1 : 1;
            }

            float horizontal = config.wallJumpHorizontalVelocity * jumpDir;
            float vertical = config.wallJumpVerticalVelocity;

            // Bonus opcional por superficie bouncy
            WallSurface surface = GetCurrentClingSurface();
            if (surface != null && surface.isBouncy)
            {
                horizontal *= surface.wallJumpBoostMultiplier;
                vertical *= surface.wallJumpBoostMultiplier;
            }

            rb.linearVelocity = new Vector2(horizontal, vertical);

            // Mirar en direccion del salto
            if (jumpDir > 0 && !facingRight) Flip();
            else if (jumpDir < 0 && facingRight) Flip();

            wallJumpControlLockTimer = config.wallJumpControlLockTime;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            wallCoyoteTimer = 0f;
            input.ConsumeJumpPressed();

            // GDD: despues de un salto de pared, el doble salto queda disponible.
            airJumpsRemaining = config.maxAirJumps;
            currentState = MovementState.WallJump;

            if (animatorBridge != null)
            {
                animatorBridge.TriggerWallJump();
            }
        }

        private void ApplyHorizontalMovement()
        {
            if (wallJumpControlLockTimer > 0f)
            {
                return;
            }

            if (currentState == MovementState.WallCling)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            float targetSpeed = CalculateTargetSpeed();
            float accel = GetAcceleration();

            float currentX = rb.linearVelocity.x;
            float newX;

            if (currentState == MovementState.Slide)
            {
                newX = Mathf.MoveTowards(currentX, 0f, config.slideDeceleration * Time.fixedDeltaTime);
            }
            else if (Mathf.Abs(targetSpeed) > 0.01f)
            {
                newX = Mathf.MoveTowards(currentX, targetSpeed, accel * Time.fixedDeltaTime);
            }
            else
            {
                newX = Mathf.MoveTowards(currentX, 0f, accel * Time.fixedDeltaTime);
            }

            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }

        private float CalculateTargetSpeed()
        {
            float moveX = input.Move.x;

            if (currentState == MovementState.Slide)
            {
                return slideDirection * config.slideSpeed;
            }

            if (currentState == MovementState.WallCling)
            {
                // En cling no nos movemos horizontalmente por input normal.
                return 0f;
            }

            if (Mathf.Abs(moveX) < 0.01f)
            {
                return 0f;
            }

            if (IsCrouching && sensors.IsGrounded)
            {
                return Mathf.Sign(moveX) * config.crouchSpeed;
            }

            bool wantsSprint = input.SprintHeld && sensors.IsGrounded && !IsCrouching;
            float speed = wantsSprint ? config.sprintSpeed : config.runSpeed;
            return Mathf.Sign(moveX) * speed;
        }

        private float GetAcceleration()
        {
            if (sensors.IsGrounded)
            {
                return Mathf.Abs(input.Move.x) > 0.01f ? config.groundAcceleration : config.groundDeceleration;
            }

            float airAccel = Mathf.Abs(input.Move.x) > 0.01f ? config.airAcceleration : config.groundDeceleration;
            return airAccel * config.airControlMultiplier;
        }

        private void ApplyWallBehaviors()
        {
            if (sensors.IsGrounded)
            {
                return;
            }

            bool pushingTowardWall = IsPushingTowardWall();
            bool isClingWall = IsTouchingClingWallOnCurrentSide();
            bool wantsCling = config.enableWallCling && isClingWall && pushingTowardWall && input.SprintHeld && clingStaminaCurrent > 0.05f;

            if (wantsCling)
            {
                ApplyWallCling();
                return;
            }

            // Wall slide normal (Ground o ClingWall si no se agarra)
            bool canWallSlide = wallDirection != 0 && pushingTowardWall && rb.linearVelocity.y < 0f;
            if (canWallSlide)
            {
                Vector2 velocity = rb.linearVelocity;
                if (velocity.y < config.wallSlideSpeed)
                {
                    velocity.y = config.wallSlideSpeed;
                }
                rb.linearVelocity = velocity;
            }
        }

        private void ApplyWallCling()
        {
            WallSurface surface = GetCurrentClingSurface();
            float drainMultiplier = surface != null ? surface.staminaDrainMultiplier : 1f;
            float climbMultiplier = surface != null ? surface.climbSpeedMultiplier : 1f;

            float verticalInput = input.Move.y;
            float targetY = 0f;
            float drain = config.clingStaminaDrainPerSecond * drainMultiplier;

            if (verticalInput > 0.2f)
            {
                targetY = config.clingClimbSpeed * climbMultiplier;
                drain += config.clingClimbDrainPerSecond * drainMultiplier;
            }
            else if (verticalInput < -0.2f)
            {
                targetY = -config.clingSlideDownSpeed * climbMultiplier;
                drain *= 0.8f;
            }
            else
            {
                targetY = 0f;
            }

            rb.linearVelocity = new Vector2(0f, targetY);
            clingStaminaCurrent -= drain * Time.fixedDeltaTime;
            if (clingStaminaCurrent < 0f)
            {
                clingStaminaCurrent = 0f;
            }

            currentState = MovementState.WallCling;
        }

        private void ApplyGravityModifiers()
        {
            if (currentState == MovementState.WallCling)
            {
                rb.gravityScale = 0f;
                return;
            }

            float gravityScale = config.gravityScale;
            Vector2 velocity = rb.linearVelocity;

            if (velocity.y < -0.01f)
            {
                gravityScale = config.gravityScale * config.fallGravityMultiplier;
            }
            else if (velocity.y > 0.01f && !input.JumpHeld)
            {
                gravityScale = config.gravityScale * config.jumpCutGravityMultiplier;
            }

            rb.gravityScale = gravityScale;
        }

        private void ClampFallSpeed()
        {
            if (currentState == MovementState.WallCling)
            {
                return;
            }

            Vector2 velocity = rb.linearVelocity;
            if (velocity.y < config.maxFallSpeed)
            {
                velocity.y = config.maxFallSpeed;
                rb.linearVelocity = velocity;
            }
        }

        private void UpdateFacingDirection()
        {
            if (currentState == MovementState.Slide || currentState == MovementState.WallCling)
            {
                return;
            }

            if (wallJumpControlLockTimer > 0f)
            {
                return;
            }

            float moveX = input.Move.x;
            if (moveX > 0.05f && !facingRight)
            {
                Flip();
            }
            else if (moveX < -0.05f && facingRight)
            {
                Flip();
            }
        }

        private void Flip()
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (facingRight ? 1f : -1f);
            transform.localScale = scale;
        }

        private void UpdateState()
        {
            if (currentState == MovementState.WallCling)
            {
                // Si ya no cumple condiciones, salir del cling.
                bool stillCling = !sensors.IsGrounded && IsTouchingClingWallOnCurrentSide() && IsPushingTowardWall() && input.SprintHeld && clingStaminaCurrent > 0.05f && config.enableWallCling;
                if (stillCling)
                {
                    return;
                }
            }

            bool grounded = sensors.IsGrounded;
            bool wantsCrouch = input.CrouchHeld;
            bool wantsSprint = input.SprintHeld;
            float absX = Mathf.Abs(input.Move.x);
            float absVelX = Mathf.Abs(rb.linearVelocity.x);

            // Iniciar slide.
            if (config.enableSlide && grounded && currentState != MovementState.Slide)
            {
                bool canStartSlide = wantsCrouch && wantsSprint && absX > 0.1f && slideCooldownTimer <= 0f;
                if (canStartSlide && absVelX > config.runSpeed * 0.8f)
                {
                    EnterSlide();
                }
            }

            // Mantener/terminar slide.
            if (currentState == MovementState.Slide)
            {
                bool mustStopSlide = slideTimer <= 0f || !grounded || Mathf.Abs(rb.linearVelocity.x) < 0.2f;
                if (mustStopSlide)
                {
                    ExitSlide();
                }
                else
                {
                    currentState = MovementState.Slide;
                    return;
                }
            }

            // Agachado.
            if (grounded && (wantsCrouch || (colliderAdjustedForCrouch && sensors.CeilingAbove)))
            {
                EnterCrouch();
                currentState = MovementState.Crouch;
                return;
            }

            if (colliderAdjustedForCrouch && !sensors.CeilingAbove)
            {
                ExitCrouchOrSlide();
            }

            if (!grounded)
            {
                bool pushingTowardWall = IsPushingTowardWall();
                bool isClingWall = IsTouchingClingWallOnCurrentSide();
                bool clingActive = config.enableWallCling && isClingWall && pushingTowardWall && input.SprintHeld && clingStaminaCurrent > 0.05f;
                if (clingActive)
                {
                    currentState = MovementState.WallCling;
                    return;
                }

                bool wallSliding = wallDirection != 0 && pushingTowardWall && rb.linearVelocity.y < 0f;
                if (wallSliding)
                {
                    currentState = MovementState.WallSlide;
                    return;
                }

                currentState = rb.linearVelocity.y > 0.01f ? MovementState.Jump : MovementState.Fall;
                return;
            }

            if (absX > 0.01f)
            {
                currentState = wantsSprint ? MovementState.Sprint : MovementState.Run;
            }
            else
            {
                currentState = MovementState.Idle;
            }
        }

        private bool IsPushingTowardWall()
        {
            if (wallDirection == 0)
            {
                return false;
            }

            float moveX = input.Move.x;
            if (wallDirection == 1)
            {
                return moveX > 0.1f;
            }

            return moveX < -0.1f;
        }

        private bool IsTouchingClingWallOnCurrentSide()
        {
            if (wallDirection == 1)
            {
                return sensors.IsTouchingClingWallRight;
            }

            if (wallDirection == -1)
            {
                return sensors.IsTouchingClingWallLeft;
            }

            return false;
        }

        private NekoAscend.Platforms.OneWayDrop GetOneWayPlatformBelow()
        {
            Vector2 origin = bodyCollider != null ? (Vector2)bodyCollider.bounds.center : (Vector2)transform.position;
            RaycastHit2D hit = Physics2D.BoxCast(origin, new Vector2(0.6f, 0.1f), 0f, Vector2.down, 1f);
            if (hit.collider != null)
            {
                return hit.collider.GetComponent<NekoAscend.Platforms.OneWayDrop>();
            }
            return null;
        }

        private WallSurface GetCurrentClingSurface()
        {
            Vector2 origin = bodyCollider != null ? (Vector2)bodyCollider.bounds.center : (Vector2)transform.position;
            Vector2 direction = wallDirection == 0 ? Vector2.right * (facingRight ? 1 : -1) : Vector2.right * wallDirection;
            float distance = 0.6f;
            LayerMask clingMask = LayerMask.GetMask("ClingWall");
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, clingMask);
            if (hit.collider != null)
            {
                return hit.collider.GetComponent<WallSurface>();
            }

            return null;
        }

        private void RechargeClingStamina()
        {
            if (clingStaminaCurrent >= config.clingStaminaMax)
            {
                clingStaminaCurrent = config.clingStaminaMax;
                return;
            }

            clingStaminaCurrent += config.clingRechargeRate * Time.deltaTime;
            if (clingStaminaCurrent > config.clingStaminaMax)
            {
                clingStaminaCurrent = config.clingStaminaMax;
            }
        }

        private void EnterSlide()
        {
            EnterCrouch();
            currentState = MovementState.Slide;
            slideTimer = config.slideDuration;
            slideCooldownTimer = config.slideCooldown;
            slideDirection = facingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(slideDirection * config.slideSpeed, rb.linearVelocity.y);
        }

        private void ExitSlide()
        {
            slideCooldownTimer = config.slideCooldown;
            if (input.CrouchHeld || sensors.CeilingAbove)
            {
                currentState = MovementState.Crouch;
                return;
            }

            ExitCrouchOrSlide();
        }

        private void EnterCrouch()
        {
            if (bodyCollider == null || colliderAdjustedForCrouch)
            {
                return;
            }

            float newHeight = originalColliderSize.y * config.crouchColliderHeightMultiplier;
            float heightDiff = originalColliderSize.y - newHeight;

            bodyCollider.size = new Vector2(originalColliderSize.x, newHeight);
            bodyCollider.offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y - (heightDiff / 2f));
            colliderAdjustedForCrouch = true;
        }

        private void ExitCrouchOrSlide()
        {
            if (bodyCollider == null || !colliderAdjustedForCrouch)
            {
                currentState = MovementState.Idle;
                return;
            }

            if (sensors.CeilingAbove)
            {
                return;
            }

            bodyCollider.size = originalColliderSize;
            bodyCollider.offset = originalColliderOffset;
            colliderAdjustedForCrouch = false;
        }
    }
}
