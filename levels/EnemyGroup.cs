using Godot;

// Рахує живих ворогів серед своїх дочірніх вузлів.
// Коли не лишилося жодного, надсилає AllDefeated (для дверей, хвиль, перемоги).
public partial class EnemyGroup : Node2D
{
	[Signal] public delegate void AllDefeatedEventHandler();

	private int _alive = 0;

	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			if (child is Enemy enemy)
			{
				_alive++;
				enemy.Died += OnEnemyDied;
			}
		}
	}

	private void OnEnemyDied()
	{
		_alive--;
		if (_alive == 0)
		{
			GD.Print("Перемога!");
			EmitSignal(SignalName.AllDefeated);
		}
	}
}
