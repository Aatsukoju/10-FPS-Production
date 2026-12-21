using Godot;
using System;

public partial class CameraShake : Camera2D
{
	// Called when the node enters the scene tree for the first time.
	private float _shakeDuration = 0.5f; // Duration of the shake effect in seconds
	private float _shakeTimer = 0.0f;
	private float _shakeStrength = 5.0f; // Strength of the shake effect
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_shakeTimer > 0)
		{
			_shakeTimer -= (float)delta;
			// Apply the shake effect (e.g., random offset)
			float fade = _shakeTimer / _shakeDuration; // Calculate the divisor based on remaining time
			Offset = new Vector2(
				(float)GD.RandRange(-_shakeStrength, _shakeStrength) * fade,
				(float)GD.RandRange(-_shakeStrength, _shakeStrength) * fade
			);
		}
		else
		{
			// Reset the camera position when shake is done
			Offset = Vector2.Zero;
		}
	}
	public void Shake(float duration, float strength)
	{
		_shakeDuration = duration;
		_shakeTimer = duration;
		_shakeStrength = strength;
	}

}
