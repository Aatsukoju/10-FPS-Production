using Godot;
using System;

public partial class Dummy : CharacterBody2D, IHittable
{
	[Export] public int Health = 3;
	[Export] public float Friction = 1500.0f;
	[Export] public float KnockbackForce = 400.0f;
	[Export] public float FlashDuration = 0.1f;
	private Sprite2D _sprite;
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
	}
	public override void _PhysicsProcess(double delta)
	{
		float deltaTime = (float)delta;
		Velocity = Velocity.MoveToward(Vector2.Zero, Friction * deltaTime);
		MoveAndSlide();
	}
	public void TakeHit(int damage, Vector2 knockback)
	{
		Health -= damage;
		GD.Print($"Dummy took {damage} damage! Remaining health: {Health}");
		Velocity += knockback * KnockbackForce;
		_sprite.Modulate = new Color(3, 3, 3); 
		Tween tween = CreateTween();
		tween.TweenProperty(_sprite, "modulate", Colors.White, FlashDuration);
	}

}
