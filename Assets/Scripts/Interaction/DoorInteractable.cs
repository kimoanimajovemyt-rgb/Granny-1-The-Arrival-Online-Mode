using UnityEngine;

/// <summary>A lightweight hinged door. Optionally consumes a required inventory item.</summary>
public sealed class DoorInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform doorLeaf;
    [SerializeField] private float openAngle = 95f;
    [SerializeField] private float animationSpeed = 180f;
    [SerializeField] private string requiredItemId = "key";
    private bool isOpen;
    private bool isUnlocked;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Awake()
    {
        if (doorLeaf == null) doorLeaf = transform;
        closedRotation = doorLeaf.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        isUnlocked = string.IsNullOrEmpty(requiredItemId);
    }

    private void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        doorLeaf.localRotation = Quaternion.RotateTowards(
            doorLeaf.localRotation, target, animationSpeed * Time.deltaTime);
    }

    public string GetPrompt(PlayerInteractor interactor)
    {
        if (!isUnlocked && !interactor.Inventory.HasItem(requiredItemId))
            return "PORTA TRANCADA — PRECISA DE UMA CHAVE";
        return isOpen ? "INTERAGIR — FECHAR PORTA" : "INTERAGIR — ABRIR PORTA";
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (!isUnlocked)
        {
            if (!interactor.Inventory.RemoveItem(requiredItemId)) return;
            isUnlocked = true;
        }
        isOpen = !isOpen;
    }
}
