using System.Collections.Generic;

public class Inventory : IComponent
{
    public int Capacity { get; set; } = 3;

    public List<int> ItemIds { get; } = new();

    public IComponent Clone()
    {
        Inventory inventoryClone = new Inventory();

        inventoryClone.Capacity = Capacity;
        inventoryClone.ItemIds.AddRange(ItemIds);

        return inventoryClone;
    }
}