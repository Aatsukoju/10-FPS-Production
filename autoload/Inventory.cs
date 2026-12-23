using Godot;
using System.Collections.Generic;

//namespace METANOIA.autoload;

public partial class Inventory : Node
{
    [Signal] public delegate void ChangedEventHandler();

    private readonly Dictionary<string, int> _items = new();

    public void Add(string id, int amount = 1)
    {
        _items[id] = Count(id) + amount;
        EmitSignal(SignalName.Changed);
    }

    public bool Remove(string id, int amount = 1)
    {
        if (Count(id) < amount) return false;
        _items[id] -= amount;
        if (_items[id] == 0) _items.Remove(id);
        EmitSignal(SignalName.Changed);
        return true;
    }

    public int Count(string id) => _items.TryGetValue(id, out var n) ? n : 0;

    //for savings
    public Dictionary<string, int> Snapshot() => new(_items);
}