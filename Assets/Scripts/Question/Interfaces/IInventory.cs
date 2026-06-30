/// <summary>
/// Stub interface used by quest rewards to add items to an inventory.
/// Any real inventory system must provide a component implementing this interface.
/// </summary>
public interface IInventory
{
    /// <summary>
    /// Adds the specified amount of an item to the inventory.
    /// </summary>
    void AddItem(string itemId, int amount = 1);

    /// <summary>
    /// Returns whether the inventory contains at least one of the specified item.
    /// </summary>
    bool HasItem(string itemId);
}
