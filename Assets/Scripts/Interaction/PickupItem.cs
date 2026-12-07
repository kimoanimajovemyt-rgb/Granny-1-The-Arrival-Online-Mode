using UnityEngine;

/// <summary>Collectible prototype object stored in the local inventory.</summary>
public sealed class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemId = "key";
    [SerializeField] private string displayName = "Chave";
    private bool collected;

    public string GetPrompt(PlayerInteractor interactor)
    {
        return collected ? "" : "INTERAGIR — PEGAR " + displayName.ToUpperInvariant();
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (collected || !interactor.Inventory.TryAddItem(itemId)) return;
        collected = true;
        gameObject.SetActive(false);
    }
}
