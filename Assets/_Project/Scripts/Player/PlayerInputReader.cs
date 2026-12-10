using UnityEngine;
using UnityEngine.InputSystem;

namespace NekoAscend.Player
{
    /// <summary>
    /// Lee el Input System y expone el estado de entrada para Nova.
    /// No contiene logica de movimiento.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private PlayerInput playerInput;

        [Header("Nombres de acciones (deben coincidir con el Input Actions)")]
        [SerializeField] private string moveActionName = "Move";
        [SerializeField] private string jumpActionName = "Jump";
        [SerializeField] private string sprintActionName = "Sprint";
        [SerializeField] private string crouchActionName = "Crouch";

        public Vector2 Move { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool JumpReleased { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }

        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private InputAction crouchAction;

        private void Awake()
        {
            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }

            if (playerInput == null)
            {
                Debug.LogError("[PlayerInputReader] No se encontro PlayerInput en el objeto.", this);
                enabled = false;
                return;
            }

            InputActionAsset actions = playerInput.actions;
            if (actions == null)
            {
                Debug.LogError("[PlayerInputReader] PlayerInput no tiene un Input Actions asset asignado.", this);
                enabled = false;
                return;
            }

            moveAction = actions.FindAction(moveActionName, throwIfNotFound: false);
            jumpAction = actions.FindAction(jumpActionName, throwIfNotFound: false);
            sprintAction = actions.FindAction(sprintActionName, throwIfNotFound: false);
            crouchAction = actions.FindAction(crouchActionName, throwIfNotFound: false);

            LogMissingAction(moveAction, moveActionName);
            LogMissingAction(jumpAction, jumpActionName);
            LogMissingAction(sprintAction, sprintActionName);
            LogMissingAction(crouchAction, crouchActionName);
        }

        private void OnEnable()
        {
            if (jumpAction != null)
            {
                jumpAction.performed += OnJumpPerformed;
                jumpAction.canceled += OnJumpCanceled;
            }
        }

        private void OnDisable()
        {
            if (jumpAction != null)
            {
                jumpAction.performed -= OnJumpPerformed;
                jumpAction.canceled -= OnJumpCanceled;
            }
        }

        private void Update()
        {
            Move = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            SprintHeld = sprintAction != null && sprintAction.IsPressed();
            CrouchHeld = crouchAction != null && crouchAction.IsPressed();

            // JumpPressed/Released son eventos de un frame; se consumen al final del Update.
            // PlayerMovement debe leerlos en Update.
        }

        public void ConsumeJumpPressed()
        {
            JumpPressed = false;
        }

        public void ConsumeJumpReleased()
        {
            JumpReleased = false;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            JumpPressed = true;
            JumpHeld = true;
        }

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            JumpHeld = false;
            JumpReleased = true;
        }

        private void LogMissingAction(InputAction action, string actionName)
        {
            if (action == null)
            {
                Debug.LogWarning($"[PlayerInputReader] No se encontro la accion '{actionName}' en el Input Actions.", this);
            }
        }
    }
}
