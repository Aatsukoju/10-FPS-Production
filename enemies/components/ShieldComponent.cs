using Godot;

// Щит: поки цілий, не пропускає шкоду до HP. Збивається лише у стані BreakState.
// Після зламу нічого не блокує: у якому стані ворога можна добити,
// вирішує DamageTakenByState в EnemyData.
public partial class ShieldComponent : Node, IHitModifier
{
	[Signal] public delegate void ShieldChangedEventHandler(int current,int max);
	[Export] public int MaxShield { get; set; } = 3;
	[Export] public int BreakState { get; set; } = 0;

	private int _shield;

	public override void _Ready()
	{
		_shield = MaxShield;
	}

	public int ModifyHit(int damage, int state)
	{
		if (_shield <= 0) return damage; // щита вже немає

		if (state == BreakState)
		{
			_shield = Mathf.Max(_shield - damage, 0);
			EmitSignal(SignalName.ShieldChanged,_shield,MaxShield);
		}
		return 0; // щит був цілий на момент удару
	}
}
