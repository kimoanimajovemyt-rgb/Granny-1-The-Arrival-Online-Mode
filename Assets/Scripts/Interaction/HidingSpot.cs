using UnityEngine;

/// <summary>Simple safe hide/show toggle for the greybox cabinet.</summary>
public sealed class HidingSpot : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform hiddenCameraPosition;
    [SerializeField] private Vector3 fallbackLocalOffset = new Vector3(0f, 0.15f, -0.45f);
    private PlayerInteractor occupant;
    private Vector3 originalCameraLocalPosition;
    private Quaternion originalCameraLocalRotation;
    private bool isOccupied;

    public string GetPrompt(PlayerInteractor interactor)
    {
        if (isOccupied && occupant == interactor) return "INTERAGIR — SAIR DO ESCONDERIJO";
        if (isOccupied) return "ESCONDERIJO OCUPADO";
        return "INTERAGIR — ESCONDER";
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (isOccupied)
        {
            if (occupant == interactor) Exit();
            return;
        }

        Camera camera = interactor.GetComponentInChildren<Camera>();
        MobilePlayerMotor motor = interactor.GetComponent<MobilePlayerMotor>();
        if (camera == null || motor == null) return;

        occupant = interactor;
        originalCameraLocalPosition = camera.transform.localPosition;
        originalCameraLocalRotation = camera.transform.localRotation;
        if (hiddenCameraPosition != null)
        {
            camera.transform.position = hiddenCameraPosition.position;
            camera.transform.rotation = hiddenCameraPosition.rotation;
        }
        else
        {
            camera.transform.position = transform.TransformPoint(fallbackLocalOffset);
            camera.transform.rotation = transform.rotation;
        }

        motor.SetHidden(true);
        isOccupied = true;
        interactor.SetForcedTarget(this);
    }

    private void Exit()
    {
        if (occupant == null) return;
        Camera camera = occupant.GetComponentInChildren<Camera>();
        MobilePlayerMotor motor = occupant.GetComponent<MobilePlayerMotor>();
        occupant.ClearForcedTarget(this);
        if (camera != null)
        {
            camera.transform.localPosition = originalCameraLocalPosition;
            camera.transform.localRotation = originalCameraLocalRotation;
        }
        if (motor != null) motor.SetHidden(false);
        occupant = null;
        isOccupied = false;
    }

    private void OnDisable()
    {
        if (isOccupied) Exit();
    }
}
