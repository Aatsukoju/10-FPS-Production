using METANOIA.autoload;
namespace METANOIA.items;

using Godot;

public partial class Chest : Area2D
{
	[Export] public Godot.Collections.Array<LootEntry> Loot { get; set; } = new();
	[Export] public ItemData RequiredKey { get; set; }   // порожньо = відкрите
	[Export] public bool ConsumeKey { get; set; } = true;

	private bool _opened;
	private bool _playerInside;

	public override void _Ready()
	{
		GD.Print("Chest готовий: " + Name);
		BodyEntered += b =>
		{
			GD.Print("Chest: увійшов " + b.Name);
			if (b is Player) _playerInside = true;
		};
		BodyExited += b =>
		{
			GD.Print("Chest: вийшов " + b.Name);
			if (b is Player) _playerInside = false;
		};
	}

	public override void _Process(double delta)
	{
		if (_opened || !_playerInside) return;
		if (Input.IsActionJustPressed("interact")) TryOpen();
	}

	private void TryOpen()
	{
		GD.Print("Chest: спроба відкрити");
		var inv = GetNode<Inventory>("/root/Inventory");

		if (RequiredKey != null)
		{
			if (inv.Count(RequiredKey.Id) < 1)
			{
				GD.Print($"Сундук замкнений, потрібен ключ: {RequiredKey.DisplayName}");
				return;
			}
			if (ConsumeKey) inv.Remove(RequiredKey.Id);
		}

		_opened = true;
		foreach (var entry in Loot)
		{
			if (entry?.Item == null) continue;
			if (GD.Randf() > entry.Chance) continue;
			int amount = GD.RandRange(entry.MinAmount, entry.MaxAmount);
			inv.Add(entry.Item.Id, amount);
			GD.Print($"Отримано {entry.Item.DisplayName} x{amount}");
		}
		QueueFree(); // потім замінити на анімацію відкритого сундука
	}
}
