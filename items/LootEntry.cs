namespace METANOIA.items;

using Godot;

[GlobalClass]
public partial class LootEntry : Resource
{
    [Export] public ItemData Item { get; set; }
    
    //quantity range
    [Export] public int MinAmount { get; set; } = 1;
    [Export] public int MaxAmount { get; set; } = 1;
    [Export(PropertyHint.Range, "0,1,0.05")] public float Chance { get; set; } = 1f;
}