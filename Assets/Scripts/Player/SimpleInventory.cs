using System.Collections.Generic;
using UnityEngine;

/// <summary>Small local inventory for prototype items.</summary>
public sealed class SimpleInventory : MonoBehaviour
{
    private readonly HashSet<string> items = new HashSet<string>();

    public bool HasItem(string itemId) => !string.IsNullOrEmpty(itemId) && items.Contains(itemId);

    public bool TryAddItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;
        return items.Add(itemId);
    }

    public bool RemoveItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;
        return items.Remove(itemId);
    }

    public string GetContents()
    {
        return items.Count == 0 ? "Vazio" : string.Join(", ", items);
    }
}
