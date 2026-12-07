using UnityEngine;

/// <summary>
/// CharacterController movement driven by MobileJoystick.
/// Add a CharacterController to the same GameObject.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class MobilePlayerMotor : MonoBehaviour
{
    [SerializeField] private MobileJoystick movementJoystick;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float walkSpeed = 2.2f;
    [SerializeField] private float runSpeed = 3.6f;
    [SerializeField] private float gravity = -18f;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private bool runHeld;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void SetRunHeld(bool held) => runHeld = held;

    private void Update()
    {
        Vector2 input = movementJoystick != null ? movementJoystick.Value : Vector2.zero;
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * input.y + right * input.x;
        float speed = runHeld ? runSpeed : walkSpeed;
        controller.Move(move * (speed * Time.deltaTime));

        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
