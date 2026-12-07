using UnityEngine;
using UnityEngine.UI;

/// <summary>Looks for nearby objects in the center of the screen and activates them.</summary>
public sealed class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 2.6f;
    [SerializeField] private LayerMask interactionMask = ~0;
    private IInteractable currentTarget;
    private IInteractable forcedTarget;
    private Text promptLabel;
    private SimpleInventory inventory;

    public SimpleInventory Inventory => inventory;

    private void Awake()
    {
        inventory = GetComponent<SimpleInventory>();
        if (inventory == null) inventory = gameObject.AddComponent<SimpleInventory>();
    }

    public void SetCamera(Camera value) => playerCamera = value;
    public void SetPromptLabel(Text value) => promptLabel = value;
    public void SetForcedTarget(IInteractable target) => forcedTarget = target;
    public void ClearForcedTarget(IInteractable target)
    {
        if (forcedTarget == target) forcedTarget = null;
    }

    private void Update()
    {
        currentTarget = forcedTarget;
        if (currentTarget == null && playerCamera != null &&
            Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                out RaycastHit hit, interactionDistance, interactionMask, QueryTriggerInteraction.Ignore))
        {
            MonoBehaviour[] behaviours = hit.collider.GetComponentsInParent<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IInteractable interactable)
                {
                    currentTarget = interactable;
                    break;
                }
            }
        }

        if (promptLabel != null)
            promptLabel.text = currentTarget != null ? currentTarget.GetPrompt(this) : "OLHE PARA UM OBJETO";
    }

    public void Interact()
    {
        if (currentTarget != null)
            currentTarget.Interact(this);
    }
}
