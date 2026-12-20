namespace METANOIA.items;

using Godot;

public enum ItemType { Ingredient, Food, Potion, Key }

[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export] public Texture2D Icon { get; set; }
    [Export] public ItemType Type { get; set; }
    //for food
    [Export] public int HealAmount { get; set; }
}