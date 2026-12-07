using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Drag on a designated screen area to rotate the camera.
/// Hook this component to a UI drag area, not the whole screen,
/// so joystick and buttons can receive their own touches.
/// </summary>
public sealed class TouchLook : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minimumPitch = -75f;
    [SerializeField] private float maximumPitch = 75f;

    private float pitch;

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnDrag(PointerEventData eventData)
    {
        if (cameraPivot == null) return;

        float yawDelta = eventData.delta.x * sensitivity;
        float pitchDelta = eventData.delta.y * sensitivity;

        pitch = Mathf.Clamp(pitch - pitchDelta, minimumPitch, maximumPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        if (cameraPivot.parent != null)
            cameraPivot.parent.Rotate(Vector3.up, yawDelta, Space.World);
    }
}
