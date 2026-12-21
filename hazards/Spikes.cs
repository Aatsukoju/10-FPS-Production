using Godot;

public partial class Spikes : Area2D
{
	[Export] public int Damage = 1;

	public override void _Ready()
	{
		
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is IHittable hittable)
		{
			Vector2 direction = (body.GlobalPosition - GlobalPosition).Normalized();
			hittable.TakeHit(Damage, direction);
		}
	}
}
