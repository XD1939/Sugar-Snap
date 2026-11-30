
using System;

public class Inventory : IComponent
{
    public int Capacity { get; }
    public int[] ItemIds { get; }

    public Inventory(int capacity = 3)
    {
        Capacity = capacity;
        ItemIds = new int[Capacity];
        Array.Fill(ItemIds, -1);
    }

    public bool AddItem(int itemId)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (ItemIds[i] == -1)
            {
                ItemIds[i] = itemId;
                return true;
            }
        }
        return false;
    }

    public int GetItem(int inventoryIdx)
    {
        if (inventoryIdx < 0 || inventoryIdx >= Capacity)
            return -1;

        return ItemIds[inventoryIdx];
    }

    public void EmptySlot(int inventoryIdx)
    {
        if (inventoryIdx < 0 || inventoryIdx >= Capacity)
            return;

        ItemIds[inventoryIdx] = -1;
    }

    public IComponent Clone()
    {
        Inventory clone = new(Capacity);
        Array.Copy(ItemIds, clone.ItemIds, Capacity);
        return clone;
    }
}
