using Godot;
using System;

public partial class Pickup : Area2D
{
	[Export] public ItemData Item { get; set; }
	[Export] public int Amount { get; set; } = 1;

	public override void _Ready()
	{
		GD.Print("Pickup готовий: " + Name);
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		GD.Print($"Pickup: увійшов {body.Name}");
		if (body is not Player) return;

		if (Item == null)
		{
			GD.PushWarning("Pickup: у полі Item порожньо");
			return;
		}

		var inv = GetNode<Inventory>("/root/Inventory");
		inv.Add(Item.Id, Amount);
		GD.Print($"Підібрано {Item.DisplayName} x{Amount}, тепер у інвентарі: {inv.Count(Item.Id)}");
		QueueFree();
	}
}
