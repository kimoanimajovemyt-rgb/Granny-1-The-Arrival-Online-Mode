using UnityEngine;

namespace GrannyArrival.Multiplayer
{
    /// <summary>
    /// Movimento básico com CharacterController.
    /// A interface mobile deverá chamar SetMoveInput e SetSprint.
    /// Não depende do Input Manager antigo nem de uma biblioteca de rede.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField, Min(0f)] private float walkSpeed = 3.2f;
        [SerializeField, Min(0f)] private float sprintSpeed = 4.6f;
        [SerializeField] private float gravity = -18f;

        private CharacterController controller;
        private Vector2 moveInput;
        private bool sprinting;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        /// <summary>Conecte este método ao joystick virtual da interface.</summary>
        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        /// <summary>Conecte aos eventos de pressionar/soltar o botão de corrida.</summary>
        public void SetSprint(bool enabled)
        {
            sprinting = enabled;
        }

        private void Update()
        {
            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : transform.forward;

            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;

            Vector3 move = (forward * moveInput.y) + (right * moveInput.x);
            float speed = sprinting ? sprintSpeed : walkSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 velocity = move * speed;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }
    }
}
