using UnityEngine;

namespace NekoAscend.Player
{
    /// <summary>
    /// Configuracion de movimiento de Nova. Ajusta valores desde el Inspector sin tocar codigo.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "NekoAscend/Player/Movement Config")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("Movimiento")]
        [Tooltip("Velocidad horizontal al caminar/correr.")]
        public float runSpeed = 6.5f;

        [Tooltip("Velocidad horizontal al hacer sprint.")]
        public float sprintSpeed = 10.5f;

        [Tooltip("Aceleracion horizontal en el suelo.")]
        public float groundAcceleration = 60f;

        [Tooltip("Desaceleracion horizontal en el suelo cuando no hay input.")]
        public float groundDeceleration = 70f;

        [Tooltip("Multiplicador de control horizontal en el aire (0-1).")]
        [Range(0f, 1f)]
        public float airControlMultiplier = 0.8f;

        [Tooltip("Aceleracion horizontal en el aire.")]
        public float airAcceleration = 50f;

        [Header("Agacharse / Slide")]
        [Tooltip("Velocidad horizontal maxima al estar agachado.")]
        public float crouchSpeed = 3f;

        [Tooltip("Multiplicador de altura del collider al agacharse (0.5 = mitad).")]
        [Range(0.2f, 1f)]
        public float crouchColliderHeightMultiplier = 0.55f;

        [Tooltip("Habilita el deslizamiento al agacharse durante sprint.")]
        public bool enableSlide = true;

        [Tooltip("Velocidad inicial del slide.")]
        public float slideSpeed = 11.5f;

        [Tooltip("Duracion del slide en segundos.")]
        public float slideDuration = 0.5f;

        [Tooltip("Desaceleracion aplicada durante el slide.")]
        public float slideDeceleration = 18f;

        [Tooltip("Tiempo minimo entre slides para evitar spam.")]
        public float slideCooldown = 0.4f;

        [Header("Salto")]
        [Tooltip("Velocidad vertical inicial del salto.")]
        public float jumpVelocity = 14f;

        [Tooltip("Multiplicador aplicado al soltar el boton de salto (corta el salto).")]
        [Range(0.1f, 1f)]
        public float jumpCutMultiplier = 0.5f;

        [Tooltip("Tiempo de coyote (saltar justo despues de salir del suelo).")]
        public float coyoteTime = 0.1f;

        [Tooltip("Buffer de salto (registrar salto un poco antes de tocar suelo).")]
        public float jumpBufferTime = 0.12f;

        [Tooltip("Cantidad maxima de saltos extra en el aire.")]
        public int maxAirJumps = 1;

        [Header("Gravedad / Caida")]
        [Tooltip("Multiplicador de gravedad al caer (hace la caida mas agil).")]
        public float fallGravityMultiplier = 1.6f;

        [Tooltip("Multiplicador de gravedad cuando se suelta el salto subiendo (salto variable).")]
        public float jumpCutGravityMultiplier = 2.0f;

        [Tooltip("Velocidad maxima de caida (valor negativo).")]
        public float maxFallSpeed = -20f;

        [Header("Paredes (Slide/Jump)")]
        [Tooltip("Velocidad maxima de caida al deslizarse por pared.")]
        public float wallSlideSpeed = -2.5f;

        [Tooltip("Impulso horizontal del salto de pared (se aleja de la pared).")]
        public float wallJumpHorizontalVelocity = 9f;

        [Tooltip("Impulso vertical del salto de pared.")]
        public float wallJumpVerticalVelocity = 13.5f;

        [Tooltip("Tiempo que se bloquea el control horizontal tras salto de pared.")]
        public float wallJumpControlLockTime = 0.15f;

        [Tooltip("Tiempo de coyote para salto de pared.")]
        public float wallCoyoteTime = 0.1f;

        [Tooltip("Si tocar pared recarga el doble salto.")]
        public bool wallTouchRefillsAirJumps = true;

        [Header("Paredes de tela/esponja (Cling)")]
        [Tooltip("Habilita adherencia en paredes ClingWall.")]
        public bool enableWallCling = true;

        [Tooltip("Energia maxima de agarre (segundos).")]
        public float clingStaminaMax = 3f;

        [Tooltip("Consumo base de energia por segundo al estar agarrado.")]
        public float clingStaminaDrainPerSecond = 1f;

        [Tooltip("Consumo extra por segundo al trepar.")]
        public float clingClimbDrainPerSecond = 0.6f;

        [Tooltip("Velocidad al trepar en pared adherente.")]
        public float clingClimbSpeed = 2.5f;

        [Tooltip("Velocidad al bajar en pared adherente.")]
        public float clingSlideDownSpeed = 3f;

        [Tooltip("Multiplicador de recarga de energia en suelo.")]
        public float clingRechargeRate = 6f;

        [Header("General")]
        [Tooltip("Escala de gravedad del Rigidbody2D recomendada (referencia).")]
        public float gravityScale = 3f;
    }
}
