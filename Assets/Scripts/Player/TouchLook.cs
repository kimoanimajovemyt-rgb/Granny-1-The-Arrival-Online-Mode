using UnityEngine;
using UnityEngine.EventSystems;

public sealed class TouchLook : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minimumPitch = -75f;
    [SerializeField] private float maximumPitch = 75f;
    private float pitch;

    public void SetCameraPivot(Transform pivot) => cameraPivot = pivot;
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
