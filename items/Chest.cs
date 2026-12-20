using METANOIA.autoload;
using Godot;
namespace METANOIA.items;

public partial class Chest : Area2D
{
    [Export] public ItemData Item { get; set; }
    [Export] public int Amount { get; set; } = 1;
    private bool _opened;

    public override void _Ready() => BodyEntered += OnBodyEntered;

    private void OnBodyEntered(Node2D body)
    {
        if (_opened || !body.IsInGroup("player")) return;
        _opened = true;
        GetNode<Inventory>("/root/Inventory").Add(Item.Id, Amount);
        //change for opening animation
        QueueFree();
    }
}