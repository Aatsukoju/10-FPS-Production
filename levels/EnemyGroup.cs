using Godot;

// Рахує живих ворогів серед своїх дочірніх вузлів.
// Коли не лишилося жодного, надсилає AllDefeated.
public partial class EnemyGroup : Node2D
{
	[Signal] public delegate void AllDefeatedEventHandler();

	private int _alive = 0;

	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			// TODO 1: перевір, чи child — це Enemy
			if(child is Enemy e){
			_alive++;
			e.Died+=OnEnemyDied;
			}
			// TODO 2: якщо так, збільш _alive
			// TODO 3: підпишись на його сигнал Died → OnEnemyDied
		}
	}

	private void OnEnemyDied()
	{
		// TODO 4: зменш _alive
		_alive--;
		if(_alive<=0){
		GD.Print("You win");
		EmitSignal(SignalName.AllDefeated);
		}

		// TODO 5: якщо нікого не лишилося, виведи "Перемога!" і надішли сигнал AllDefeated
	}
}
