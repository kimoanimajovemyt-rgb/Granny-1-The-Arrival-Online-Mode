using UnityEngine;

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
    private bool isHidden;

    private void Awake() => controller = GetComponent<CharacterController>();

    public void SetJoystick(MobileJoystick joystick) => movementJoystick = joystick;
    public void SetCameraTransform(Transform camera) => cameraTransform = camera;
    public void SetRunHeld(bool held) => runHeld = held;
    public void SetHidden(bool hidden) => isHidden = hidden;

    private void Update()
    {
        if (isHidden) return;

        Vector2 input = movementJoystick != null ? movementJoystick.Value : Vector2.zero;
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 move = forward * input.y + right * input.x;
        controller.Move(move * ((runHeld ? runSpeed : walkSpeed) * Time.deltaTime));
        if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
